import {test,expect,login,nav,logout,shot,unique,token,call,newPerson,fixtureEvent,route} from './support.js'
function future(days,hour){const d=new Date();d.setDate(d.getDate()+days);d.setHours(hour,0,0,0);return new Date(d-d.getTimezoneOffset()*60000).toISOString().slice(0,16)}
test('organiser creates, edits, publishes and cancels an event and manages its roster',async({page,request},info)=>{
 const tag=unique(),cat=await call(request,'POST','categories',await token(request,'Admin'),{name:'Engineering '+tag}),title='Design systems forum '+tag
 await login(page,'Organiser');await expect(page.getByText('Available seats',{exact:true})).toBeVisible();await shot(page,info,'organiser-overview')
 await page.getByRole('link',{name:'Create event'}).click();await page.getByLabel('Event title').fill(title);await page.getByLabel('Description').fill('A design review for cross-functional engineering teams.')
 await page.getByLabel('Category',{exact:true}).selectOption(cat.id);await page.getByLabel('Venue').fill('Seminar hall');await page.getByLabel('Starts at').fill(future(4,11))
 await page.getByLabel('Ends at').fill(future(4,13));await page.getByLabel('Registration closes').fill(future(3,17));await page.getByLabel('Maximum capacity').fill('1')
 await shot(page,info,'create-event');await page.getByRole('button',{name:'Create draft'}).click();await expect(page.getByRole('heading',{name:title})).toBeVisible()
 const id=new URL(page.url()).pathname.split('/').pop()
 await page.getByRole('link',{name:'Edit event'}).click();await page.getByLabel('Event format').selectOption('Online');await page.getByLabel('HTTPS meeting link').fill('https://example.test/meeting/'+tag);await page.getByRole('button',{name:'Save changes'}).click()
 await page.getByRole('button',{name:'Publish event'}).click();await page.getByRole('dialog').getByRole('button',{name:'Publish event'}).click();await expect(page.getByText('Published',{exact:true})).toBeVisible()
 const one=await newPerson(request,'Alex Morgan'),two=await newPerson(request,'Sam Keller')
 await call(request,'POST','events/'+id+'/bookings',one.accessToken)
 await page.getByRole('link',{name:'Manage participants'}).click();await page.getByRole('button',{name:'Add participant'}).click();await page.getByLabel('Participant account ID').fill(two.user.id);await page.getByRole('button',{name:'Register participant'}).click()
 await expect(page.getByRole('cell',{name:'Waitlisted',exact:true})).toBeVisible();await shot(page,info,'participants');await page.getByLabel('Booking status').selectOption('Waitlisted');await expect(page.getByRole('table')).toContainText('Sam Keller');await expect(page.getByRole('table')).not.toContainText('Alex Morgan')
 await page.getByLabel('Booking status').selectOption('Confirmed');await page.getByRole('button',{name:'Cancel booking'}).click();await page.getByRole('dialog').getByRole('button',{name:'Cancel booking'}).click();await expect(page.getByRole('table')).toContainText('Sam Keller')
 await route(page,'/account/organiser/events/'+id);await page.getByRole('link',{name:'Event report'}).click();await expect(page.getByRole('heading',{name:title})).toBeVisible()
 await route(page,'/account/organiser/events/'+id);await page.getByRole('button',{name:'Cancel event'}).click();await page.getByRole('dialog').getByRole('button',{name:'Cancel event'}).click();await expect(page.getByText('Cancelled',{exact:true})).toBeVisible()
 await logout(page)
})
test('organiser marks attendance after start and completes a real event after its end',async({page,request})=>{
 const person=await newPerson(request,'Attendance participant'),event=await fixtureEvent(request,{startMs:6500,durationMs:7000})
 await call(request,'POST','events/'+event.id+'/bookings',person.accessToken)
 await login(page,'Organiser');await expect.poll(()=>Date.now(),{timeout:15000}).toBeGreaterThan(event.start)
 const path='/account/organiser/events/'+event.id;await route(page,path+'/participants');await page.getByRole('button',{name:'Mark attendance'}).click();await page.getByLabel('Attendance for Attendance participant').selectOption('Present');await page.getByRole('button',{name:'Save attendance'}).click();await expect(page.getByRole('cell',{name:'Present',exact:true})).toBeVisible()
 await expect.poll(()=>Date.now(),{timeout:22000}).toBeGreaterThan(event.ends);await route(page,path);await page.getByRole('button',{name:'Complete event'}).click();await page.getByRole('dialog').getByRole('button',{name:'Complete event'}).click();await expect(page.getByText('Completed',{exact:true})).toBeVisible();await logout(page)
})
