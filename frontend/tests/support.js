import {test as base,expect} from '@playwright/test'
import {randomUUID} from 'node:crypto'
import {mkdir} from 'node:fs/promises'
import path from 'node:path'
export {expect}
export const test=base.extend({
  monitor:[async({page},use)=>{
    const problems=[],allowed=[]
    page.on('pageerror',e=>problems.push('Page: '+e.message))
    page.on('console',m=>{if(m.type()==='error'&&!m.text().startsWith('Failed to load resource'))problems.push('Console: '+m.text())})
    const matches=(url,status)=>allowed.some(a=>url.includes(a[0])&&a[1]===status)
    page.on('response',r=>{if(r.status()>=400&&!matches(r.url(),r.status()))problems.push(r.status()+' '+new URL(r.url()).pathname)})
    page.on('requestfailed',r=>{const failure=r.failure()?.errorText||'';if(!failure.includes('ERR_ABORTED')&&!matches(r.url(),0))problems.push(failure+' '+new URL(r.url()).pathname)})
    await use((route,status)=>allowed.push([route,status]))
    expect(problems).toEqual([])
  },{auto:true}],
})
export const unique=()=>randomUUID().slice(0,8)
export function credentials(slot){const email=process.env['DevelopmentSeed__'+slot+'__Email'],password=process.env['DevelopmentSeed__'+slot+'__Password']
 if(!email||!password)throw new Error('Set the DevelopmentSeed email and password environment variables for '+slot+' before running browser tests.')
 return {email,password}}
export async function call(request,method,route,token,body){
 const res=await request.fetch('http://localhost:5080/api/'+route,{method,data:body,headers:token?{Authorization:'Bearer '+token}:{}})
 expect(res.ok(),method+' '+route+' returned '+res.status()).toBeTruthy()
 const text=await res.text();return text?JSON.parse(text):null
}
export async function token(request,slot){return (await call(request,'POST','auth/login',null,credentials(slot))).accessToken}
export async function newPerson(request,name='Workshop participant'){
 const email='member-'+unique()+'@example.test',password='Eh7!'+randomUUID()
 await call(request,'POST','auth/register',null,{displayName:name,email,password})
 const result=await call(request,'POST','auth/login',null,{email,password})
 return {...result,email,password}
}
export async function fixtureEvent(request,{title,capacity=1,startMs=86400000,durationMs=7200000,category}={}){
 const admin=await token(request,'Admin'),owner=await token(request,'Organiser')
 const cat=category||await call(request,'POST','categories',admin,{name:'Programme '+unique()})
 const start=Date.now()+startMs,ends=start+durationMs
 const e=await call(request,'POST','events',owner,{title:title||'Workshop '+unique(),description:'Working session for registered participants.',type:'Offline',venue:'Conference hall',categoryId:cat.id,
 capacity,startsAt:new Date(start).toISOString(),endsAt:new Date(ends).toISOString(),registrationClosesAt:new Date(start-500).toISOString()})
 await call(request,'POST','events/'+e.id+'/publish',owner)
 return {...e,start,ends}
}
export async function login(page,identity){
 const {email,password}=typeof identity==='string'?credentials(identity):identity
 await page.goto('/login');await page.getByLabel('Email address').fill(email)
 await page.getByLabel('Password',{exact:true}).fill(password);await page.getByRole('button',{name:'Sign in',exact:true}).click()
 await expect(page.getByRole('heading',{name:/Workspace overview|Organiser overview|My overview/})).toBeVisible()
}
export async function nav(page,label){
 const mobile=page.getByRole('button',{name:'Open navigation'})
 if(await mobile.isVisible())await mobile.click()
 await page.getByRole('navigation',{name:'Workspace navigation'}).getByRole('link',{name:label,exact:true}).click()
}
export async function logout(page){await page.getByRole('button',{name:'Account menu'}).click();await page.getByRole('button',{name:'Sign out of all sessions'}).click();await expect(page).toHaveURL(/\/login$/)}
export async function route(page,p){await page.evaluate(url=>{history.pushState({},'',url);window.dispatchEvent(new PopStateEvent('popstate'))},p)}
export async function shot(page,info,name){
 await page.mouse.move(1,1)
 await page.evaluate(()=>document.fonts.ready)
 expect(await page.evaluate(()=>document.documentElement.scrollWidth<=window.innerWidth)).toBe(true)
 const folder=process.env.EVENTHUB_CAPTURE_DIR
 if(folder){await mkdir(folder,{recursive:true});await page.screenshot({path:path.join(folder,info.project.name+'-'+name+'.png'),animations:'disabled'})}
}
