import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { PageHeader, EmptyState } from '../components/shared.jsx'
import { PiggyBank, Plus, X, Wallet, TrendingDown, Target } from '../icons.jsx'

export default function Budget() {
  const [budget, setBudget] = useState(null)
  const [monthlyBudget, setMonthlyBudget] = useState('')
  const [showSet, setShowSet] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    loadBudget()
  }, [])

  const loadBudget = () => {
    api.getBudgetStatus().then(setBudget).catch(() => {})
  }

  const handleSet = async (e) => {
    e.preventDefault()
    setError('')
    try {
      await api.setBudget({ monthlyBudget: parseFloat(monthlyBudget) })
      await loadBudget()
      setShowSet(false)
      setMonthlyBudget('')
    } catch (err) { setError(err.message) }
  }

  const getProgressClass = () => {
    if (!budget) return 'progress-safe'
    if (budget.spendingPercentage >= 100) return 'progress-danger'
    if (budget.spendingPercentage >= 75) return 'progress-warning'
    return 'progress-safe'
  }

  return (
    <div>
      <PageHeader
        title="Budget"
        subtitle="Set a monthly limit and monitor your flat's spending"
        icon={PiggyBank}
        actionLabel={showSet ? 'Cancel' : 'Set Budget'}
        actionIcon={showSet ? X : Plus}
        onAction={() => setShowSet(!showSet)}
      />

      {error && <div className="error-msg">{error}</div>}

      {showSet && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <form onSubmit={handleSet}>
            <div className="form-group">
              <label>Monthly Budget (₹)</label>
              <input type="number" step="1" value={monthlyBudget} onChange={e => setMonthlyBudget(e.target.value)} required />
            </div>
            <button className="btn" type="submit"><Plus size={16} /> Save Budget</button>
          </form>
        </div>
      )}

      {budget ? (
        <>
        <div className="dashboard-grid">
          <div className="stat-card">
            <div className="stat-head">
              <div><h4>Monthly Budget</h4><div className="stat-value">₹{budget.monthlyBudget}</div></div>
              <div className="stat-icon indigo"><Target size={24} /></div>
            </div>
          </div>
          <div className="stat-card">
            <div className="stat-head">
              <div><h4>Spent This Month</h4><div className="stat-value">₹{budget.totalSpentThisMonth}</div></div>
              <div className="stat-icon pink"><TrendingDown size={24} /></div>
            </div>
          </div>
          <div className="stat-card">
            <div className="stat-head">
              <div><h4>Remaining</h4><div className="stat-value" style={{ color: budget.isOverBudget ? '#ef4444' : '#10b981' }}>₹{budget.remainingBudget}</div></div>
              <div className="stat-icon green"><Wallet size={24} /></div>
            </div>
          </div>
        </div>
        <div className="card">
          <h3>This Month's Status</h3>
          <div className="progress-bar">
            <div
              className={`progress-fill ${getProgressClass()}`}
              style={{ width: `${Math.min(budget.spendingPercentage, 100)}%` }}
            />
          </div>
          <p style={{ textAlign: 'center', marginTop: '0.5rem' }}>
            <span className={`tag ${budget.isOverBudget ? 'tag-red' : budget.spendingPercentage >= 75 ? 'tag-yellow' : 'tag-green'}`}>
              {budget.status} — {budget.spendingPercentage.toFixed(1)}% used
            </span>
          </p>
        </div>
        </>
      ) : (
        <EmptyState message='No budget set yet. Click "Set Budget" to get started.' icon={PiggyBank} />
      )}
    </div>
  )
}
