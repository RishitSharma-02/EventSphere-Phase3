import {lazy,Suspense} from 'react'
import {Navigate,Route,Routes,useParams} from 'react-router-dom'
import Shell from './layouts/Shell'
import AuthPage from './pages/auth/AuthPage'
import Recovery from './pages/auth/Recovery'
import {StatusPage} from './pages/auth/StatusPage'
import Profile from './pages/auth/Profile'
import {UserGate,RoleGate} from './routes/access'
import Categories from './pages/admin/Categories'
import Users from './features/users/Users'
import Settings from './pages/admin/Settings'
import EventList from './features/events/EventList'
import EventDetail from './features/events/EventDetail'
import EventForm from './features/events/EventForm'
import Bookings from './features/bookings/Bookings'
import Participants from './features/bookings/Participants'
import Reports from './features/events/Reports'
import Notifications from './features/notifications/Notifications'
import OrganiserDashboard from './pages/organiser/Dashboard'
import ParticipantDashboard from './pages/participant/Dashboard'
import {useAuth,accountArea} from './context/AuthContext'
const AdminDashboard=lazy(()=>import('./pages/admin/Dashboard'))
function Dashboard(){const {area}=useParams();return area==='admin'?<Suspense fallback={<p role="status">Loading overview…</p>}><AdminDashboard/></Suspense>:area==='organiser'?<OrganiserDashboard/>:<ParticipantDashboard/>}
function Home(){const {session}=useAuth();return <Navigate replace to={session?'/account/'+accountArea(session.user):'/login'}/>}
export default function App(){return <Routes><Route index element={<Home/>}/><Route element={<Shell/>}><Route path="login" element={<AuthPage key="login"/>}/><Route path="register" element={<AuthPage key="register" register/>}/><Route path="forgot-password" element={<Recovery key="request"/>}/><Route path="reset-password" element={<Recovery key="reset" reset/>}/></Route>
<Route path="account/:area" element={<UserGate/>}><Route index element={<Dashboard/>}/><Route path="events" element={<EventList/>}/><Route path="events/:id" element={<EventDetail/>}/><Route path="profile" element={<Profile/>}/><Route path="notifications" element={<Notifications/>}/>
<Route element={<RoleGate allowed={['admin','organiser']}/>}><Route path="events/new" element={<EventForm/>}/><Route path="events/:id/edit" element={<EventForm/>}/><Route path="events/:id/participants" element={<Participants/>}/><Route path="events/:id/report" element={<Reports/>}/><Route path="reports" element={<Reports/>}/></Route>
<Route element={<RoleGate allowed={['admin']}/>}><Route path="users" element={<Users/>}/><Route path="categories" element={<Categories/>}/><Route path="settings" element={<Settings/>}/></Route>
<Route element={<RoleGate allowed={['participant']}/>}><Route path="bookings" element={<Bookings/>}/></Route></Route><Route path="*" element={<StatusPage/>}/></Routes>}
