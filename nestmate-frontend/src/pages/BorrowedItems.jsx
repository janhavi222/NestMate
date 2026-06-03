import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { useFlat } from '../hooks/useFlat.js'
import { PageHeader, ErrorMessage, EmptyState, TabSwitcher } from '../components/shared.jsx'
import { Package, Plus, X, CheckCircle2 } from '../icons.jsx'

export default function BorrowedItems() {
  const [lentItems, setLentItems] = useState([])
  const [borrowedItems, setBorrowedItems] = useState([])
  const { flat } = useFlat()
  const [showAdd, setShowAdd] = useState(false)
  const [itemName, setItemName] = useState('')
  const [borrowedById, setBorrowedById] = useState('')
  const [error, setError] = useState('')
  const [tab, setTab] = useState('lent')

  useEffect(() => {
    loadItems()
  }, [])

  const loadItems = async () => {
    api.getLentItems().then(setLentItems).catch(() => {})
    api.getBorrowedItems().then(setBorrowedItems).catch(() => {})
  }

  const handleAdd = async (e) => {
    e.preventDefault()
    setError('')
    try {
      await api.addBorrowedItem({ itemName, borrowedById: parseInt(borrowedById) })
      await loadItems()
      setShowAdd(false)
      setItemName(''); setBorrowedById('')
    } catch (err) { setError(err.message) }
  }

  const handleReturn = async (id) => {
    await api.markAsReturned(id)
    await loadItems()
  }

  const items = tab === 'lent' ? lentItems : borrowedItems

  return (
    <div>
      <PageHeader
        title="Borrowed Items"
        subtitle="Keep track of what you've lent and borrowed"
        icon={Package}
        actionLabel={showAdd ? 'Cancel' : 'Lend Item'}
        actionIcon={showAdd ? X : Plus}
        onAction={() => setShowAdd(!showAdd)}
      />

      <ErrorMessage message={error} />

      <TabSwitcher
        tabs={[
          { key: 'lent', label: 'Lent by Me' },
          { key: 'borrowed', label: 'Borrowed by Me' }
        ]}
        activeTab={tab}
        onTabChange={setTab}
      />

      {showAdd && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <form onSubmit={handleAdd}>
            <div className="form-group">
              <label>Item Name</label>
              <input value={itemName} onChange={e => setItemName(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Borrowed By (select flatmate)</label>
              <select value={borrowedById} onChange={e => setBorrowedById(e.target.value)} required>
                <option value="">Select</option>
                {flat?.members?.map(m => (
                  <option key={m.id} value={m.id}>{m.name}</option>
                ))}
              </select>
            </div>
            <button className="btn" type="submit"><Plus size={16} /> Add Item</button>
          </form>
        </div>
      )}

      <div className="item-list">
        {items.length === 0 && <EmptyState message={tab === 'lent' ? "You haven't lent anything yet." : "You haven't borrowed anything."} icon={Package} />}
        {items.map(item => (
          <div className="item-row" key={item.id}>
            <div className="item-info">
              <div className="row-icon"><Package size={20} /></div>
              <div>
              <h4>{item.itemName}</h4>
              <p>
                {tab === 'lent' ? `Borrowed by ${item.borrowedByName}` : `Owned by ${item.ownerName}`}
                {' • '}{new Date(item.borrowDate).toLocaleDateString()}
              </p>
              </div>
            </div>
            <div>
              {item.isReturned
                ? <span className="tag tag-green"><CheckCircle2 size={13} /> Returned</span>
                : tab === 'lent'
                  ? <button className="btn btn-sm" onClick={() => handleReturn(item.id)}><CheckCircle2 size={15} /> Mark Returned</button>
                  : <span className="tag tag-yellow">Pending</span>
              }
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}
