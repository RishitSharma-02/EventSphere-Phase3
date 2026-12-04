import {test,expect,login,nav,logout,shot,unique} from './support.js'
import {readFile} from 'node:fs/promises'
test('admin manages the directory and categories, reviews events, exports a report and signs out',async({page,monitor},info)=>{
 const key=unique(),email='organiser-'+key+'@example.test',category='Community '+key
 await login(page,'Admin');await expect(page.getByText('Total users',{exact:true})).toBeVisible();await shot(page,info,'admin-overview')
 await nav(page,'People');await expect(page.getByRole('table')).toBeVisible();await shot(page,info,'people')
 await page.getByRole('button',{name:'Create organiser'}).click()
 const dialog=page.getByRole('dialog')
 await dialog.getByLabel('Full name').fill('Community organiser');await dialog.getByLabel('Email address').fill(email);await dialog.getByLabel('Password',{exact:true}).fill('Ee9!'+crypto.randomUUID());await dialog.getByRole('button',{name:'Create account'}).click()
 await expect(dialog).toHaveCount(0);await page.getByLabel('Search people').fill(email);await expect(page.getByText(email,{exact:true})).toBeVisible()
 await page.getByRole('button',{name:'View details'}).click();await dialog.getByLabel('Assign role').selectOption('Participant');await dialog.getByRole('button',{name:'Change role'}).click()
 await dialog.getByRole('button',{name:'Confirm',exact:true}).click();await expect(page.getByRole('cell',{name:'Participant',exact:true})).toBeVisible()
 await page.getByRole('button',{name:'View details'}).click();await dialog.getByRole('button',{name:'Deactivate account'}).click();await dialog.getByRole('button',{name:'Confirm',exact:true}).click()
 await page.getByLabel('Account status').selectOption('false');await expect(page.getByRole('cell',{name:'Inactive',exact:true})).toBeVisible()
 await nav(page,'Categories');await page.getByRole('button',{name:'Create category'}).click();await dialog.getByLabel('Category name').fill(category);await dialog.getByRole('button',{name:'Save category'}).click()
 await page.getByLabel('Search categories').fill(category);await expect(page.getByRole('cell',{name:category,exact:true})).toBeVisible()
 await page.getByRole('button',{name:'Create category'}).click();await dialog.getByLabel('Category name').fill(category);monitor('/api/categories',409);await dialog.getByRole('button',{name:'Save category'}).click();await expect(dialog.getByRole('alert')).toContainText('already exists')
 await page.keyboard.press('Escape');
await page.getByRole('row').filter({
  has: page.getByRole('cell', {
    name: category,
    exact: true
  })
}).getByRole('button', {
  name: 'Edit',
  exact: true
}).click();
await dialog.getByLabel('Category name').fill(category+' revised');
await dialog.getByRole('button',{name:'Save category'}).click();
 await expect(page.getByText(category+' revised',{exact:true})).toBeVisible();await page.getByRole('row').filter({has:page.getByRole('cell',{name:category+' revised',exact:true})}).getByRole('button',{name:'Delete',exact:true}).click();await dialog.getByRole('button',{name:'Delete category'}).click();await expect(page.getByRole('cell',{name:category+' revised',exact:true})).toHaveCount(0)
 await nav(page,'Events');await expect(page.getByRole('heading',{name:'All events'})).toBeVisible();await nav(page,'Reports')
 const download=page.waitForEvent('download');await page.getByRole('button',{name:'Registrations CSV'}).click();const file=await download
 expect(file.suggestedFilename()).toBe('registrations.csv');expect(await readFile(await file.path(),'utf8')).toContain('BookingId,EventId')
 await shot(page,info,'reports');await nav(page,'Settings');await page.getByLabel('Reminder lead time (hours)').fill('24');await page.getByRole('button',{name:'Save settings'}).click();await expect(page.getByRole('status')).toContainText('saved')
 await logout(page)
})
