export const roles = ['Super Admin', 'Event Organiser', 'Participant']
export const areas = { 'Super Admin': 'admin', 'Event Organiser': 'organiser', Participant: 'participant' }
export const areaName = { admin: 'Administration', organiser: 'Organiser workspace', participant: 'Participant workspace' }
export const date = (input, options = {}) => new Intl.DateTimeFormat(undefined, { day: 'numeric', month: 'short', year: 'numeric', ...options }).format(new Date(input))
export const time = input => new Intl.DateTimeFormat(undefined, { hour: 'numeric', minute: '2-digit' }).format(new Date(input))
export const stamp = input => date(input) + ' · ' + time(input)
export const number = value => new Intl.NumberFormat().format(value)
export function localInput(input) {
  if (!input) return ''
  const d = new Date(input)
  return new Date(d.getTime() - d.getTimezoneOffset() * 60000).toISOString().slice(0, 16)
}
export function eventActions(e, now = Date.now()) {
  const future = Date.parse(e.startsAt) > now
  const beforeEnd = Date.parse(e.endsAt) > now
  const open = Date.parse(e.registrationClosesAt) > now && future
  return {
    edit: e.status === 'Draft' || (e.status === 'Published' && future), delete: e.status === 'Draft',
    publish: e.status === 'Draft' && open, cancel: e.status === 'Published' && beforeEnd,
    complete: e.status === 'Published' && !beforeEnd, register: e.status === 'Published' && open,
    cancelBooking: e.status === 'Published' && future,
    attendance: ['Published', 'Completed'].includes(e.status) && !future,
  }
}
export const kindName = kind => ({Confirmed:'Booking confirmed',Waitlisted:'Added to waitlist',WaitlistPromoted:'Seat confirmed',EventCancelled:'Event cancelled',BookingCancelled:'Booking cancelled',EventReminder:'Upcoming event'}[kind] || kind)
export function initials(name) { return (name || '').trim().split(/\s+/).slice(0,2).map(word => word[0]).join('').toUpperCase() }
export function dateBoundary(value, nextDay = false) {
  if (!value) return ''
  const d = new Date(value + 'T00:00')
  if (nextDay) d.setDate(d.getDate() + 1)
  return d.toISOString()
}
