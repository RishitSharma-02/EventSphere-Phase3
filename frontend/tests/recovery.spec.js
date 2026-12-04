import {test,expect,newPerson} from './support.js'
import {readdir,readFile,unlink} from 'node:fs/promises'
import {homedir} from 'node:os'
import path from 'node:path'

test('private development recovery code resets the password through the browser',async({page,request})=>{
 const person=await newPerson(request)
 await page.goto('/login')
 await page.getByRole('link',{name:'Forgot password?'}).click()
 // Wait for the new route, not the identically named email field on login.
 await expect(page).toHaveURL(/\/forgot-password$/)
 await expect(page.getByRole('heading',{name:'Forgot password?',exact:true})).toBeVisible()
 await page.getByLabel('Email address').fill(person.email)
 await expect(page.getByLabel('Email address')).toHaveValue(person.email)
 const [requested]=await Promise.all([
   page.waitForResponse(r=>new URL(r.url()).pathname==='/api/auth/forgot-password'&&r.request().method()==='POST',{timeout:15000}),
   page.getByRole('button',{name:'Request recovery code'}).click(),
 ])
 expect(requested.status(),'Recovery request must be accepted by the API').toBe(202)
 await expect(page.getByRole('status')).toContainText('If your account is eligible')
 const folder=path.join(process.env.LOCALAPPDATA || process.env.XDG_DATA_HOME || path.join(homedir(),'.local','share'),'EventHub','reset-mail')
 let token
 for(const name of await readdir(folder)){if(!name.endsWith('.json'))continue;const filename=path.join(folder,name),message=JSON.parse(await readFile(filename,'utf8'));if(message.email===person.email){token=message.token;await unlink(filename);break}}
 expect(Boolean(token)).toBe(true)
 await page.getByRole('link',{name:'Use a recovery code'}).click()
 await expect(page).toHaveURL(/\/reset-password$/)
 await expect(page.getByRole('heading',{name:'Reset password',exact:true})).toBeVisible()
 await page.getByLabel('Email address').fill(person.email)
 await expect(page.getByLabel('Email address')).toHaveValue(person.email)
 await page.getByLabel('Recovery code').fill(token)
 const password='Reset7!'+crypto.randomUUID()
 await page.getByLabel('Password',{exact:true}).fill(password)
 const [reset]=await Promise.all([
   page.waitForResponse(r=>new URL(r.url()).pathname==='/api/auth/reset-password'&&r.request().method()==='POST',{timeout:15000}),
   page.getByRole('button',{name:'Save new password'}).click(),
 ])
 expect(reset.status(),'Password reset must succeed on the API').toBe(204)
 await expect(page.getByRole('status')).toContainText('Password updated')
 await page.getByRole('link',{name:'Back to sign in'}).click()
 await expect(page).toHaveURL(/\/login$/)
 await expect(page.getByRole('heading',{name:'Sign in to EventSphere',exact:true})).toBeVisible()
 await page.getByLabel('Email address').fill(person.email)
 await page.getByLabel('Password',{exact:true}).fill(password)
 await page.getByRole('button',{name:'Sign in',exact:true}).click()
 await expect(page.getByRole('heading',{name:'My overview'})).toBeVisible()
})
