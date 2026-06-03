import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { useAuth } from '../context/AuthContext.jsx'
import { PageHeader } from '../components/shared.jsx'
import { Home, Users, KeyRound, Calendar, Plus, LogIn, Crown, User, Copy, Check, ShieldPlus, UserMinus, Pencil, X } from '../icons.jsx'

export default function Flat() {
  const { user } = useAuth()
  const [flat, setFlat] = useState(null)
  const [showCreate, setShowCreate] = useState(false)
  const [showJoin, setShowJoin] = useState(false)
  const [flatName, setFlatName] = useState('')
  const [joinCode, setJoinCode] = useState('')
  const [error, setError] = useState('')
  const [copied, setCopied] = useState(false)
  const [editingName, setEditingName] = useState(false)
  const [nameInput, setNameInput] = useState('')

  useEffect(() => {
    loadFlat()
  }, [])

  const loadFlat = () => {
    api.getMyFlat().then(setFlat).catch(() => setFlat(null))
  }

  const copyCode = async () => {
    if (!flat?.joinCode) return
    try {
      await navigator.clipboard.writeText(flat.joinCode)
      setCopied(true)
      setTimeout(() => setCopied(false), 1500)
    } catch { /* clipboard unavailable */ }
  }

  const handleRename = async (e) => {
    e.preventDefault()
    setError('')
    if (nameInput.trim().length > 50) {
      setError('Flat name must be 50 characters or fewer.')
      return
    }
    try {
      const updated = await api.updateFlat({ flatName: nameInput })
      setFlat(updated)
      setEditingName(false)
    } catch (err) { setError(err.message) }
  }

  const handleMakeAdmin = async (memberId) => {
    setError('')
    try {
      const updated = await api.makeAdmin(memberId)
      setFlat(updated)
    } catch (err) { setError(err.message) }
  }

  const handleRemove = async (memberId) => {
    setError('')
    if (!window.confirm('Remove this member from the flat?')) return
    try {
      const updated = await api.removeMember(memberId)
      setFlat(updated)
    } catch (err) { setError(err.message) }
  }

  const handleCreate = async (e) => {
    e.preventDefault()
    setError('')
    try {
      const result = await api.createFlat({ flatName })
      setFlat(result)
      setShowCreate(false)
      setFlatName('')
    } catch (err) { setError(err.message) }
  }

  const handleJoin = async (e) => {
    e.preventDefault()
    setError('')
    try {
      const result = await api.joinFlat({ joinCode })
      setFlat(result)
      setShowJoin(false)
      setJoinCode('')
    } catch (err) { setError(err.message) }
  }

  if (flat) {
    const isAdmin = flat.members?.some(m => m.id === user?.userId && m.role === 'Admin')
    return (
      <div>
        <PageHeader title="Your Flat" subtitle="Flat details and members" icon={Home} showAction={false} />
        {error && <div className="error-msg">{error}</div>}
        <div className="dashboard-grid">
          <div className="stat-card">
            <div className="stat-head" style={{ alignItems: 'flex-start' }}>
              <div style={{ flex: 1, minWidth: 0 }}>
                <h4>Flat Name</h4>
                {editingName ? (
                  <>
                    <form onSubmit={handleRename} style={{ display: 'flex', alignItems: 'center', gap: '0.4rem', marginTop: '0.35rem' }}>
                      <input value={nameInput} onChange={e => setNameInput(e.target.value)} required autoFocus style={{ flex: 1, minWidth: 0 }} />
                      <button className="btn btn-sm" type="submit" title="Save" disabled={nameInput.length > 50} style={{ height: 38, width: 38, padding: 0, display: 'grid', placeItems: 'center', flexShrink: 0 }}><Check size={15} /></button>
                      <button className="btn btn-sm btn-secondary" type="button" title="Cancel" onClick={() => setEditingName(false)} style={{ height: 38, width: 38, padding: 0, display: 'grid', placeItems: 'center', flexShrink: 0 }}><X size={15} /></button>
                    </form>
                    {nameInput.length > 50 && (
                      <p style={{ color: 'var(--danger)', fontSize: '0.8rem', marginTop: '0.35rem' }}>
                        Flat name must be 50 characters or fewer ({nameInput.length}/50).
                      </p>
                    )}
                  </>
                ) : (
                  <div className="stat-value" style={{ fontSize: '1.4rem', overflowWrap: 'anywhere', wordBreak: 'break-word' }}>{flat.flatName}</div>
                )}
              </div>
              {!editingName && <div className="stat-icon indigo" style={{ marginLeft: '0.75rem', flexShrink: 0 }}><Home size={24} /></div>}
            </div>
            {isAdmin && !editingName && (
              <button className="btn btn-sm btn-secondary" style={{ marginTop: '0.75rem' }} onClick={() => { setNameInput(flat.flatName); setEditingName(true) }}>
                <Pencil size={15} /> Edit name
              </button>
            )}
          </div>
          <div className="stat-card">
            <div className="stat-head">
              <div><h4>Join Code</h4><div className="stat-value" style={{ fontFamily: 'monospace', letterSpacing: '0.1em' }}>{flat.joinCode}</div></div>
              <div className="stat-icon amber"><KeyRound size={24} /></div>
            </div>
            <button className="btn btn-sm btn-secondary" style={{ marginTop: '0.75rem' }} onClick={copyCode}>
              {copied ? <><Check size={15} /> Copied!</> : <><Copy size={15} /> Copy code</>}
            </button>
          </div>
          <div className="stat-card">
            <div className="stat-head">
              <div><h4>Members</h4><div className="stat-value">{flat.members?.length || 0}</div></div>
              <div className="stat-icon teal"><Users size={24} /></div>
            </div>
            <p className="stat-sub">Created {new Date(flat.createdDate).toLocaleDateString()}</p>
          </div>
        </div>
        <h3 className="section-heading"><Users size={20} color="#2563eb" /> Members ({flat.members?.length || 0})</h3>
        <div className="item-list">
          {flat.members?.map(m => (
            <div className="item-row" key={m.id}>
              <div className="item-info">
                <div className="row-icon">{(m.name || '?')[0]?.toUpperCase()}</div>
                <div>
                  <h4>{m.name} {m.id === user?.userId && <span style={{ color: 'var(--text-muted)', fontWeight: 500 }}>(you)</span>}</h4>
                  <p>{m.email}</p>
                </div>
              </div>
              <div style={{ display: 'flex', alignItems: 'center', gap: '0.6rem' }}>
                <span className={`tag ${m.role === 'Admin' ? 'tag-blue' : 'tag-green'}`}>
                  {m.role === 'Admin' ? <Crown size={13} /> : <User size={13} />} {m.role}
                </span>
                {isAdmin && m.id !== user?.userId && (
                  <>
                    {m.role !== 'Admin' && (
                      <button className="btn btn-sm btn-secondary" title="Make admin" onClick={() => handleMakeAdmin(m.id)}>
                        <ShieldPlus size={15} /> Make admin
                      </button>
                    )}
                    <button className="btn btn-sm btn-danger-outline" title="Remove member" onClick={() => handleRemove(m.id)}>
                      Remove
                    </button>
                  </>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>
    )
  }

  return (
    <div>
      <PageHeader title="Flat" subtitle="Create a new flat or join an existing one" icon={Home} showAction={false} />
      {error && <div className="error-msg">{error}</div>}
      <p style={{ marginBottom: '1.5rem', color: '#64748b' }}>You're not part of a flat yet. Create one or join with a code.</p>
      <div style={{ display: 'flex', gap: '1rem', marginBottom: '2rem' }}>
        <button className="btn btn-sm" onClick={() => { setShowCreate(true); setShowJoin(false) }}><Plus size={16} /> Create Flat</button>
        <button className="btn btn-sm btn-secondary" onClick={() => { setShowJoin(true); setShowCreate(false) }}><LogIn size={16} /> Join Flat</button>
      </div>

      {showCreate && (
        <div className="card">
          <h3>Create a Flat</h3>
          <form onSubmit={handleCreate}>
            <div className="form-group">
              <label>Flat Name</label>
              <input value={flatName} onChange={e => setFlatName(e.target.value)} required />
            </div>
            <button className="btn" type="submit">Create</button>
          </form>
        </div>
      )}

      {showJoin && (
        <div className="card">
          <h3>Join a Flat</h3>
          <form onSubmit={handleJoin}>
            <div className="form-group">
              <label>Join Code</label>
              <input value={joinCode} onChange={e => setJoinCode(e.target.value)} required />
            </div>
            <button className="btn" type="submit">Join</button>
          </form>
        </div>
      )}
    </div>
  )
}
