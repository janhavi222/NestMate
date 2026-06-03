import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { PageHeader, EmptyState } from '../components/shared.jsx'
import { Receipt, Plus, X, Pencil, Trash2, History, Wallet } from '../icons.jsx'

export default function Expenses() {
  const [expenses, setExpenses] = useState([])
  const [flat, setFlat] = useState(null)
  const [showAdd, setShowAdd] = useState(false)
  const [editingExpense, setEditingExpense] = useState(null)
  const [amount, setAmount] = useState('')
  const [category, setCategory] = useState('')
  const [description, setDescription] = useState('')
  const [splitType, setSplitType] = useState('Equal')
  const [selectedUsers, setSelectedUsers] = useState([])
  const [customSplits, setCustomSplits] = useState([])
  const [expandedHistory, setExpandedHistory] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    api.getMyFlat().then(f => {
      setFlat(f)
      if (f?.id) api.getFlatExpenses(f.id).then(setExpenses).catch(() => {})
    }).catch(() => {})
  }, [])

  const handleAdd = async (e) => {
    e.preventDefault()
    setError('')
    try {
      const payload = {
        amount: parseFloat(amount),
        category,
        description,
        splitType
      }

      if (splitType === 'Selected') {
        if (selectedUsers.length === 0) {
          setError('Select at least one person')
          return
        }
        payload.selectedUserIds = selectedUsers
      } else if (splitType === 'Custom') {
        if (customSplits.length === 0) {
          setError('Add custom split amounts')
          return
        }
        payload.customSplits = customSplits
      }

      if (editingExpense) {
        await api.updateExpense(editingExpense.id, payload)
      } else {
        await api.addExpense(payload)
      }
      const updated = await api.getFlatExpenses(flat.id)
      setExpenses(updated)
      resetForm()
    } catch (err) { setError(err.message) }
  }

  const resetForm = () => {
    setShowAdd(false)
    setEditingExpense(null)
    setAmount(''); setCategory(''); setDescription('')
    setSplitType('Equal'); setSelectedUsers([]); setCustomSplits([])
  }

  const startEdit = (exp) => {
    setEditingExpense(exp)
    setAmount(String(exp.amount))
    setCategory(exp.category)
    setDescription(exp.description)
    setSplitType('Equal')
    setSelectedUsers([])
    setCustomSplits([])
    setShowAdd(true)
  }

  const handleDelete = async (expId) => {
    if (!confirm('Are you sure you want to delete this expense?')) return
    try {
      await api.deleteExpense(expId)
      const updated = await api.getFlatExpenses(flat.id)
      setExpenses(updated)
    } catch (err) { setError(err.message) }
  }

  const toggleHistory = (expId) => {
    setExpandedHistory(expandedHistory === expId ? null : expId)
  }

  const toggleUser = (userId) => {
    setSelectedUsers(prev =>
      prev.includes(userId) ? prev.filter(id => id !== userId) : [...prev, userId]
    )
  }

  const updateCustomSplit = (userId, amt) => {
    setCustomSplits(prev => {
      const existing = prev.find(s => s.userId === userId)
      if (existing) {
        return prev.map(s => s.userId === userId ? { ...s, amount: parseFloat(amt) || 0 } : s)
      }
      return [...prev, { userId, amount: parseFloat(amt) || 0 }]
    })
  }

  if (!flat) {
    return <div><h2>Expenses</h2><p style={{ color: '#6b7280', marginTop: '1rem' }}>Join a flat first to track expenses.</p></div>
  }

  return (
    <div>
      <PageHeader
        title="Expenses"
        subtitle="Track and split shared costs with your flatmates"
        icon={Receipt}
        actionLabel={showAdd ? 'Cancel' : 'Add Expense'}
        actionIcon={showAdd ? X : Plus}
        onAction={() => { if (showAdd) resetForm(); else setShowAdd(true) }}
      />

      {error && <div className="error-msg">{error}</div>}

      {showAdd && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <form onSubmit={handleAdd}>
            <div className="form-group">
              <label>Amount (₹)</label>
              <input type="number" step="0.01" value={amount} onChange={e => setAmount(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Category</label>
              <select value={category} onChange={e => setCategory(e.target.value)} required>
                <option value="">Select</option>
                <option value="Rent">Rent</option>
                <option value="Groceries">Groceries</option>
                <option value="Utilities">Utilities</option>
                <option value="Food">Food</option>
                <option value="Transport">Transport</option>
                <option value="Entertainment">Entertainment</option>
                <option value="Other">Other</option>
              </select>
            </div>
            <div className="form-group">
              <label>Description</label>
              <input value={description} onChange={e => setDescription(e.target.value)} />
            </div>
            <div className="form-group">
              <label>Split Type</label>
              <select value={splitType} onChange={e => setSplitType(e.target.value)}>
                <option value="Equal">Equal (all members)</option>
                <option value="Selected">Equal (selected people)</option>
                <option value="Custom">Custom amounts</option>
              </select>
            </div>

            {splitType === 'Selected' && (
              <div className="form-group">
                <label>Select people to split with:</label>
                <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.5rem', marginTop: '0.5rem' }}>
                  {flat.members?.map(m => (
                    <label key={m.id} style={{
                      display: 'flex', alignItems: 'center', gap: '0.3rem',
                      padding: '0.4rem 0.8rem', borderRadius: '6px', cursor: 'pointer',
                      background: selectedUsers.includes(m.id) ? '#dbeafe' : '#f3f4f6',
                      border: selectedUsers.includes(m.id) ? '2px solid #2563eb' : '2px solid transparent'
                    }}>
                      <input
                        type="checkbox"
                        checked={selectedUsers.includes(m.id)}
                        onChange={() => toggleUser(m.id)}
                        style={{ width: 'auto' }}
                      />
                      {m.name}
                    </label>
                  ))}
                </div>
                {selectedUsers.length > 0 && amount && (
                  <p style={{ marginTop: '0.5rem', color: '#6b7280', fontSize: '0.85rem' }}>
                    Each pays: ₹{(parseFloat(amount) / selectedUsers.length).toFixed(2)}
                  </p>
                )}
              </div>
            )}

            {splitType === 'Custom' && (
              <div className="form-group">
                <label>Enter amount for each person:</label>
                {flat.members?.map(m => (
                  <div key={m.id} style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginTop: '0.5rem' }}>
                    <span style={{ minWidth: '100px' }}>{m.name}</span>
                    <input
                      type="number"
                      step="0.01"
                      placeholder="0.00"
                      style={{ width: '120px' }}
                      onChange={e => updateCustomSplit(m.id, e.target.value)}
                    />
                  </div>
                ))}
                {customSplits.length > 0 && (
                  <p style={{ marginTop: '0.5rem', color: '#6b7280', fontSize: '0.85rem' }}>
                    Total split: ₹{customSplits.reduce((sum, s) => sum + s.amount, 0).toFixed(2)}
                    {amount && ` / ₹${parseFloat(amount).toFixed(2)}`}
                  </p>
                )}
              </div>
            )}

            <div style={{ display: 'flex', gap: '0.5rem' }}>
              <button className="btn" type="submit">{editingExpense ? <><Pencil size={16} /> Update Expense</> : <><Plus size={16} /> Add Expense</>}</button>
              {editingExpense && (
                <button className="btn btn-secondary" type="button" onClick={resetForm}>Cancel</button>
              )}
            </div>
          </form>
        </div>
      )}

      <div className="item-list">
        {expenses.length === 0 && <EmptyState message="No expenses yet. Add your first one!" icon={Receipt} />}
        {expenses.map(exp => (
          <div className="item-row" key={exp.id} style={{ flexDirection: 'column', alignItems: 'stretch' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
              <div className="item-info">
                <div className="row-icon"><Wallet size={20} /></div>
                <div>
                <h4>₹{exp.amount} — {exp.category}</h4>
                <p>{exp.description} • Paid by {exp.paidByUserName} • {new Date(exp.createdDate).toLocaleDateString()}</p>
                {exp.modifiedDate && (
                  <p style={{ fontSize: '0.75rem', color: '#f59e0b' }}>
                    Modified by {exp.modifiedByUserName} on {new Date(exp.modifiedDate).toLocaleDateString()}
                  </p>
                )}
                </div>
              </div>
              <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
                <button className="btn btn-sm" onClick={() => startEdit(exp)}><Pencil size={15} /> Edit</button>
                <button className="btn btn-sm btn-danger" onClick={() => handleDelete(exp.id)}><Trash2 size={15} /> Delete</button>
                {exp.history?.length > 0 && (
                  <button className="btn btn-sm btn-secondary" onClick={() => toggleHistory(exp.id)}>
                    <History size={15} /> History ({exp.history.length})
                  </button>
                )}
              </div>
            </div>
            <div style={{ marginTop: '0.5rem', display: 'flex', flexWrap: 'wrap', gap: '0.5rem' }}>
              {exp.splits?.map((s, i) => (
                <span key={i} className="tag tag-green">
                  {s.userName}: ₹{s.shareAmount}
                </span>
              ))}
            </div>
            {expandedHistory === exp.id && exp.history?.length > 0 && (
              <div style={{ marginTop: '0.75rem', padding: '0.75rem', background: '#f9fafb', borderRadius: '6px' }}>
                <h4 style={{ fontSize: '0.85rem', marginBottom: '0.5rem' }}>Edit History</h4>
                {exp.history.map((h, i) => (
                  <div key={i} style={{ fontSize: '0.8rem', padding: '0.3rem 0', borderBottom: '1px solid #e5e7eb' }}>
                    <strong>{h.action}</strong> by {h.modifiedByUserName} on {new Date(h.modifiedDate).toLocaleString()}
                    {h.changesDescription && (
                      <div style={{ color: '#2563eb', marginTop: '2px', fontWeight: 500 }}>
                        Changes: {h.changesDescription}
                      </div>
                    )}
                    <div style={{ color: '#6b7280', marginTop: '2px' }}>
                      Previous: ₹{h.previousAmount} — {h.previousCategory} {h.previousDescription && `(${h.previousDescription})`}
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        ))}
      </div>
    </div>
  )
}
