import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { PageHeader } from '../components/shared.jsx'
import { Users, Crown, User, PieChart } from '../icons.jsx'

export default function Profiles() {
  const [profiles, setProfiles] = useState([])
  const [flat, setFlat] = useState(null)
  const [selectedProfile, setSelectedProfile] = useState(null)

  useEffect(() => {
    api.getMyFlat().then(f => {
      setFlat(f)
      if (f?.id) api.getFlatmateProfiles(f.id).then(setProfiles).catch(() => {})
    }).catch(() => {})
  }, [])

  if (!flat) {
    return <div><h2>Flatmate Profiles</h2><p style={{ color: '#6b7280', marginTop: '1rem' }}>Join a flat first.</p></div>
  }

  return (
    <div>
      <PageHeader title="Flatmates" subtitle="Spending insights for everyone in your flat" icon={Users} showAction={false} />

      <div className="dashboard-grid">
        {profiles.map(p => (
          <div
            key={p.userId}
            className="card"
            style={{ cursor: 'pointer', border: selectedProfile?.userId === p.userId ? '2px solid #2563eb' : '1px solid #e5e7eb' }}
            onClick={() => setSelectedProfile(selectedProfile?.userId === p.userId ? null : p)}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.75rem' }}>
              <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem', minWidth: 0, flex: 1 }}>
                <div className="avatar" style={{ width: 44, height: 44, borderRadius: '50%', background: '#2563eb', color: 'white', display: 'grid', placeItems: 'center', fontWeight: 700, flexShrink: 0 }}>
                  {(p.name || '?')[0]?.toUpperCase()}
                </div>
                <div style={{ minWidth: 0 }}>
                  <h3 style={{ margin: 0 }}>{p.name}</h3>
                  <p style={{ color: '#64748b', fontSize: '0.85rem', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>{p.email}</p>
                </div>
              </div>
              <span className={`tag ${p.role === 'Admin' ? 'tag-blue' : 'tag-green'}`} style={{ flexShrink: 0, whiteSpace: 'nowrap' }}>{p.role === 'Admin' ? <Crown size={13} /> : <User size={13} />} {p.role}</span>
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '0.75rem', marginTop: '1rem' }}>
              <div>
                <p style={{ color: '#6b7280', fontSize: '0.75rem' }}>Total Paid</p>
                <p style={{ fontWeight: '600' }}>₹{p.totalPaid.toFixed(0)}</p>
              </div>
              <div>
                <p style={{ color: '#6b7280', fontSize: '0.75rem' }}>Total Owes</p>
                <p style={{ fontWeight: '600' }}>₹{p.totalOwed.toFixed(0)}</p>
              </div>
              <div>
                <p style={{ color: '#6b7280', fontSize: '0.75rem' }}>Net Balance</p>
                <p style={{ fontWeight: '600', color: p.netBalance >= 0 ? '#10b981' : '#ef4444' }}>
                  {p.netBalance >= 0 ? '+' : ''}₹{p.netBalance.toFixed(0)}
                </p>
              </div>
              <div>
                <p style={{ color: '#6b7280', fontSize: '0.75rem' }}>This Month</p>
                <p style={{ fontWeight: '600' }}>₹{p.spentThisMonth.toFixed(0)}</p>
              </div>
            </div>

            {/* Budget progress */}
            {p.monthlyBudget > 0 && (
              <div style={{ marginTop: '0.75rem' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.8rem', color: '#6b7280' }}>
                  <span>Budget: ₹{p.monthlyBudget}</span>
                  <span>{p.budgetPercentage.toFixed(0)}% used</span>
                </div>
                <div className="progress-bar">
                  <div
                    className={`progress-fill ${p.budgetPercentage >= 100 ? 'progress-danger' : p.budgetPercentage >= 75 ? 'progress-warning' : 'progress-safe'}`}
                    style={{ width: `${Math.min(p.budgetPercentage, 100)}%` }}
                  />
                </div>
              </div>
            )}
          </div>
        ))}
      </div>

      {/* Expanded profile detail */}
      {selectedProfile && (
        <div className="card" style={{ marginTop: '1.5rem' }}>
          <h3 className="flex-center"><PieChart size={18} color="#2563eb" /> {selectedProfile.name}'s Spending Breakdown</h3>
          {selectedProfile.spendingByCategory.length === 0 ? (
            <p style={{ color: '#6b7280', marginTop: '0.5rem' }}>No expenses yet.</p>
          ) : (
            <div style={{ marginTop: '1rem' }}>
              {selectedProfile.spendingByCategory.map((cat, i) => {
                const total = selectedProfile.spendingByCategory.reduce((sum, c) => sum + c.amount, 0)
                const pct = total > 0 ? (cat.amount / total * 100) : 0
                return (
                  <div key={i} style={{ marginBottom: '0.75rem' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: '0.9rem', marginBottom: '0.25rem' }}>
                      <span>{cat.category}</span>
                      <span style={{ fontWeight: '600' }}>₹{cat.amount.toFixed(0)} ({pct.toFixed(0)}%)</span>
                    </div>
                    <div className="progress-bar" style={{ height: '8px' }}>
                      <div className="progress-fill progress-safe" style={{ width: `${pct}%`, background: getColor(i) }} />
                    </div>
                  </div>
                )
              })}
            </div>
          )}
        </div>
      )}
    </div>
  )
}

function getColor(index) {
  const colors = ['#2563eb', '#16a34a', '#d97706', '#dc2626', '#0f766e', '#475569', '#7c3aed']
  return colors[index % colors.length]
}
