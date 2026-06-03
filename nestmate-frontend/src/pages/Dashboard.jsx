import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useAuth } from '../context/AuthContext.jsx'
import { api } from '../services/api.js'
import {
  Home, PiggyBank, KeyRound, Receipt, Users, ArrowLeftRight,
  StickyNote, Package, TrendingUp, Wallet, Plus, Sparkles, Copy, Check
} from '../icons.jsx'

const QUICK_ACTIONS = [
  { to: '/expenses', label: 'Add Expense', desc: 'Split a new bill', icon: Receipt, bg: '#2563eb' },
  { to: '/settle-up', label: 'Settle Up', desc: 'Clear balances', icon: ArrowLeftRight, bg: '#0f766e' },
  { to: '/notes', label: 'New Note', desc: 'Jot something down', icon: StickyNote, bg: '#d97706' },
  { to: '/borrowed-items', label: 'Track Item', desc: 'Lent or borrowed', icon: Package, bg: '#475569' },
]

export default function Dashboard() {
  const { user } = useAuth()
  const [flat, setFlat] = useState(null)
  const [budget, setBudget] = useState(null)
  const [expenses, setExpenses] = useState([])
  const [balances, setBalances] = useState([])
  const [copied, setCopied] = useState(false)

  const copyCode = async () => {
    if (!flat?.joinCode) return
    try {
      await navigator.clipboard.writeText(flat.joinCode)
      setCopied(true)
      setTimeout(() => setCopied(false), 1500)
    } catch { /* clipboard unavailable */ }
  }

  useEffect(() => {
    api.getMyFlat().then(f => {
      setFlat(f)
      if (f?.flatId) {
        api.getFlatExpenses(f.flatId).then(e => setExpenses(e || [])).catch(() => {})
        api.getBalances(f.flatId).then(b => setBalances(b || [])).catch(() => {})
      }
    }).catch(() => {})
    api.getBudgetStatus().then(setBudget).catch(() => {})
  }, [])

  const totalSpent = expenses.reduce((sum, e) => sum + (e.amount || 0), 0)
  const recentExpenses = [...expenses]
    .sort((a, b) => new Date(b.date || b.createdAt) - new Date(a.date || a.createdAt))
    .slice(0, 5)

  const greeting = (() => {
    const h = new Date().getHours()
    if (h < 12) return 'Good morning'
    if (h < 17) return 'Good afternoon'
    return 'Good evening'
  })()

  const fmt = (n) => `₹${(n || 0).toLocaleString('en-IN', { maximumFractionDigits: 0 })}`

  return (
    <div>
      <div className="welcome-banner">
        <h2>{greeting}, {user?.name?.split(' ')[0]}! 👋</h2>
        <p>Here's what's happening in {flat?.flatName || 'your flat'} today.</p>
      </div>

      <div className="dashboard-grid">
        <div className="stat-card">
          <div className="stat-head">
            <div>
              <h4>Your Flat</h4>
              <div className="stat-value">{flat?.flatName || 'No flat'}</div>
            </div>
            <div className="stat-icon indigo"><Home size={24} /></div>
          </div>
          <p className="stat-sub">{flat ? `${flat.members?.length || 0} flatmates` : 'Create or join a flat'}</p>
        </div>

        <div className="stat-card">
          <div className="stat-head">
            <div>
              <h4>Budget Left</h4>
              <div className="stat-value">{budget ? fmt(budget.remainingBudget) : '—'}</div>
            </div>
            <div className="stat-icon teal"><PiggyBank size={24} /></div>
          </div>
          <p className="stat-sub">
            {budget ? `${budget.status} — ${budget.spendingPercentage.toFixed(0)}% used` : 'No budget set'}
          </p>
        </div>

        <div className="stat-card">
          <div className="stat-head">
            <div>
              <h4>Total Spent</h4>
              <div className="stat-value">{fmt(totalSpent)}</div>
            </div>
            <div className="stat-icon pink"><TrendingUp size={24} /></div>
          </div>
          <p className="stat-sub">{expenses.length} expense{expenses.length !== 1 ? 's' : ''} logged</p>
        </div>

        <div className="stat-card">
          <div className="stat-head">
            <div>
              <h4>Join Code</h4>
              <div className="stat-value" style={{ fontSize: '1.4rem', fontFamily: 'monospace', letterSpacing: '0.1em' }}>
                {flat?.joinCode || '—'}
              </div>
            </div>
            <div className="stat-icon amber"><KeyRound size={24} /></div>
          </div>
          {flat?.joinCode ? (
            <button className="btn btn-sm btn-secondary" style={{ marginTop: '0.6rem' }} onClick={copyCode}>
              {copied ? <><Check size={15} /> Copied!</> : <><Copy size={15} /> Copy code</>}
            </button>
          ) : (
            <p className="stat-sub">Share with your flatmates</p>
          )}
        </div>
      </div>

      <h3 className="section-heading"><Sparkles size={20} color="#2563eb" /> Quick Actions</h3>
      <div className="quick-actions" style={{ marginBottom: '1.75rem' }}>
        {QUICK_ACTIONS.map(({ to, label, desc, icon: Icon }) => (
          <Link key={to} to={to} className="action-tile">
            <div className="tile-icon"><Icon size={22} /></div>
            <div className="tile-title">{label}</div>
            <div className="tile-desc">{desc}</div>
          </Link>
        ))}
      </div>

      <div className="grid-2">
        <div className="card">
          <h3 className="flex-center"><Receipt size={18} color="#2563eb" /> Recent Expenses</h3>
          {recentExpenses.length === 0 ? (
            <div className="empty-state" style={{ padding: '2rem 1rem' }}>
              <div className="empty-icon"><Receipt size={28} /></div>
              <p>No expenses yet. Add your first one!</p>
              <Link to="/expenses" className="btn btn-sm"><Plus size={16} /> Add Expense</Link>
            </div>
          ) : (
            <div className="item-list">
              {recentExpenses.map(e => (
                <div className="item-row" key={e.expenseId || e.id}>
                  <div className="item-info">
                    <div className="row-icon"><Wallet size={20} /></div>
                    <div>
                      <h4>{e.description || e.category}</h4>
                      <p>{e.category} · {e.paidByName || 'Someone'}</p>
                    </div>
                  </div>
                  <strong style={{ color: '#2563eb' }}>{fmt(e.amount)}</strong>
                </div>
              ))}
            </div>
          )}
        </div>

        <div className="card">
          <h3 className="flex-center"><Users size={18} color="#0f766e" /> Balances</h3>
          {balances.length === 0 ? (
            <div className="empty-state" style={{ padding: '2rem 1rem' }}>
              <div className="empty-icon"><Users size={28} /></div>
              <p>All settled up — nothing owed!</p>
            </div>
          ) : (
            <div className="item-list">
              {balances.map((b, i) => {
                const net = b.netBalance ?? b.balance ?? 0
                const positive = net >= 0
                return (
                  <div className="item-row" key={i}>
                    <div className="item-info">
                      <div className="row-icon" style={{ background: positive ? '#d1fae5' : '#fee2e2', color: positive ? '#065f46' : '#991b1b' }}>
                        {(b.userName || b.name || '?')[0]?.toUpperCase()}
                      </div>
                      <div>
                        <h4>{b.userName || b.name}</h4>
                        <p>{positive ? 'gets back' : 'owes'}</p>
                      </div>
                    </div>
                    <span className={`tag ${positive ? 'tag-green' : 'tag-red'}`}>{fmt(Math.abs(net))}</span>
                  </div>
                )
              })}
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
