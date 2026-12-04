import {test,expect,login,nav,logout,shot,unique,fixtureEvent,newPerson,call,route,token} from './support.js'
test('participant discovers events, receives a confirmed seat and a waitlist place, cancels and reads notifications',async({page,request},info)=>{
 const person=await newPerson(request,'Jordan Lee'),seat=await fixtureEvent(request,{title:'Product research workshop '+unique()}),full=await fixtureEvent(request,{title:'Cloud engineering exchange '+unique()})
 await call(request,'POST','events/'+full.id+'/bookings',(await newPerson(request)).accessToken)
 await login(page,person);await expect(page.getByText('No upcoming bookings')).toBeVisible();await nav(page,'Discover events')
 await expect(page.locator('.event-card').first()).toBeVisible();await shot(page,info,'discovery')
 for(const [event,button,status] of [[seat,'Register for event','Confirmed'],[full,'Join waitlist','Waitlisted']]){
   await page.getByLabel('Search events').fill(event.title);await page.getByRole('link',{name:event.title,exact:true}).click()
   await expect(page.getByRole('heading',{name:event.title})).toBeVisible()
   if(status==='Confirmed')await shot(page,info,'event-details')
   await page.getByRole('button',{name:button}).click();await page.getByRole('dialog').getByRole('button',{name:button}).click();await expect(page.locator('.badge-status',{hasText:status})).toBeVisible()
   await nav(page,'Discover events')
 }
 await nav(page,'My bookings');await expect(page.getByRole('table')).toContainText(seat.title);await expect(page.getByRole('table')).toContainText(full.title);await shot(page,info,'booking-history')
 await page.getByRole('link',{name:seat.title,exact:true}).click();await page.getByRole('button',{name:'Cancel booking'}).click();await page.getByRole('dialog').getByRole('button',{name:'Cancel booking'}).click()
 await expect(page.getByRole('button',{name:'Register for event'})).toBeVisible()
 await page.getByRole('link',{name:/Notifications, \d+ unread/}).click()
 await expect(page.locator('.inbox')).toContainText('Booking cancelled');await page.getByRole('button',{name:'Mark read',exact:true}).first().click()
 await page.getByRole('button',{name:'Mark all as read'}).click();await page.getByLabel('Show',{exact:true}).selectOption('true');await expect(page.getByText('No notifications',{exact:true})).toBeVisible()
 await nav(page,'My profile');await page.getByLabel('Display name').fill('Jordan Malik');await page.getByRole('button',{name:'Save profile'}).click();await expect(page.getByRole('heading',{name:'Jordan Malik'})).toBeVisible();await logout(page)
})
test('role guards, transport failure, retry and session expiry',async({page,request,context,monitor})=>{
 const person=await newPerson(request);await page.clock.install();await login(page,person)
 await expect(page.getByText('No upcoming bookings',{exact:true})).toBeVisible()
 await route(page,'/account/participant/users');await expect(page.getByRole('heading',{name:'Access restricted'})).toBeVisible();await page.getByRole('link',{name:'Back to dashboard'}).click()
 // The heading alone appears before the dashboard request completes.
 await expect(page).toHaveURL(/\/account\/participant$/)
 await expect(page.getByText('No upcoming bookings',{exact:true})).toBeVisible()
 monitor('/api/events',0);monitor('/api/categories',0);monitor('/api/notifications',0);monitor('/api/access',0)
 try {
   await context.setOffline(true)
   await nav(page,'Discover events')
   await expect(page).toHaveURL(/\/account\/participant\/events$/)
   await expect(page.getByRole('heading',{name:'Discover events',exact:true})).toBeVisible()
   // Wait for both the category lookup and event list to report the outage.
   await expect(page.getByRole('alert').filter({hasText:'Cannot reach EventSphere'})).toHaveCount(2)
   await expect(page.getByRole('button',{name:'Retry',exact:true})).toBeVisible()
 } finally { await context.setOffline(false) }
 const [events,categories]=await Promise.all([
   page.waitForResponse(r=>new URL(r.url()).pathname==='/api/events'&&r.request().method()==='GET'),
   page.waitForResponse(r=>new URL(r.url()).pathname==='/api/categories'&&r.request().method()==='GET'),
   page.getByRole('button',{name:'Retry',exact:true}).click(),
 ])
 expect(events.status()).toBe(200)
 expect(categories.status()).toBe(200)
 // Filters are visible even when the event API fails; verify real recovered data.
 await expect(page.locator('.event-cards').or(page.getByText('No matching events',{exact:true}))).toBeVisible()
 await expect(page.getByRole('alert')).toHaveCount(0)
 await expect(page.getByLabel('Search events')).toBeVisible()
 await page.clock.fastForward('01:01:00');await expect(page).toHaveURL(/\/login$/);await expect(page.getByText('Your session expired. Sign in again.')).toBeVisible()
})
test('deactivation rejects an existing browser session',async({page,request,monitor})=>{
 const person=await newPerson(request);await login(page,person);await call(request,'PUT','admin/users/'+person.user.id+'/active',await token(request,'Admin'),{isActive:false})
 monitor('/api/',401);await nav(page,'My bookings');await expect(page).toHaveURL(/\/login$/);await expect(page.getByText('Your session is no longer valid. Sign in again.')).toBeVisible()
})
