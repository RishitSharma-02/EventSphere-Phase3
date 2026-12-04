import {test,expect,newPerson} from './support.js'
import {readdir,readFile,unlink} from 'node:fs/promises'
import {homedir} from 'node:os'
import path from 'node:path'
test('private development recovery code resets the password through the browser',async({page,request,monitor})=>{
 const person=await newPerson(request);await page.goto('/login');await page.getByRole('link',{name:'Forgot password?'}).click();await page.getByLabel('Email address').fill(person.email);await page.getByRole('button',{name:'Request recovery code'}).click();await expect(page.getByRole('status')).toContainText('If your account is eligible')
 const folder=path.join(process.env.LOCALAPPDATA || process.env.XDG_DATA_HOME || path.join(homedir(),'.local','share'),'EventHub','reset-mail')
 let token
 for(const name of await readdir(folder)){if(!name.endsWith('.json'))continue;const filename=path.join(folder,name),message=JSON.parse(await readFile(filename,'utf8'));if(message.email===person.email){token=message.token;await unlink(filename);break}}
 expect(Boolean(token)).toBe(true);await page.getByRole('link',{name:'Use a recovery code'}).click();await page.getByLabel('Email address').fill(person.email);await page.getByLabel('Recovery code').fill(token);const password='Reset7!'+crypto.randomUUID()
 await page.getByLabel('Password',{exact:true}).fill(password);await page.getByRole('button',{name:'Save new password'}).click();await expect(page.getByRole('status')).toContainText('Password updated');await page.getByRole('link',{name:'Back to sign in'}).click();await page.getByLabel('Email address').fill(person.email);await page.getByLabel('Password',{exact:true}).fill(password);await page.getByRole('button',{name:'Sign in',exact:true}).click();await expect(page.getByRole('heading',{name:'My overview'})).toBeVisible()
})
