import { Link, useLocation } from 'react-router-dom'
import { useAuth } from '../context/AuthContext.jsx'
import {
  LayoutDashboard, Home, Users, Receipt, ArrowLeftRight,
  StickyNote, Package, PiggyBank, LogOut, Boxes
} from '../icons.jsx'

const NAV_ITEMS = [
  { to: '/', label: 'Dashboard', icon: LayoutDashboard },
  { to: '/flat', label: 'My Flat', icon: Home },
  { to: '/profiles', label: 'Flatmates', icon: Users },
  { to: '/expenses', label: 'Expenses', icon: Receipt },
  { to: '/settle-up', label: 'Settle Up', icon: ArrowLeftRight },
  { to: '/budget', label: 'Budget', icon: PiggyBank },
  { to: '/notes', label: 'Notes', icon: StickyNote },
  { to: '/borrowed-items', label: 'Borrowed Items', icon: Package },
]

export default function Navbar() {
  const { user, logout } = useAuth()
  const location = useLocation()

  const isActive = (path) =>
    path === '/' ? location.pathname === '/' : location.pathname.startsWith(path)

  const initials = (user?.name || 'U')
    .split(' ')
    .map(w => w[0])
    .slice(0, 2)
    .join('')
    .toUpperCase()

  return (
    <aside className="sidebar">
      <Link to="/" className="brand">
        <span className="brand-icon"><Boxes size={20} /></span>
        NestMate
      </Link>

      <div className="nav-section-label">Menu</div>
      <nav className="nav-links">
        {NAV_ITEMS.map(({ to, label, icon: Icon }) => (
          <Link key={to} to={to} className={isActive(to) ? 'active' : ''}>
            <Icon size={19} />
            {label}
          </Link>
        ))}
      </nav>

      <div className="sidebar-footer">
        <div className="user-chip">
          <div className="avatar">{initials}</div>
          <div className="user-meta">
            <div className="name">{user?.name || 'User'}</div>
            <div className="email">{user?.email || ''}</div>
          </div>
        </div>
        <button className="logout-btn" onClick={logout}>
          <LogOut size={16} />
          Logout
        </button>
      </div>
    </aside>
  )
}
