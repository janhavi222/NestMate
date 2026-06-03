import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { useFlat } from '../hooks/useFlat.js'
import { PageHeader, ErrorMessage, EmptyState, TabSwitcher } from '../components/shared.jsx'
import { StickyNote, Plus, X, Trash2, FileText } from '../icons.jsx'

export default function Notes() {
  const [myNotes, setMyNotes] = useState([])
  const [sharedNotes, setSharedNotes] = useState([])
  const { flat } = useFlat()
  const [showAdd, setShowAdd] = useState(false)
  const [title, setTitle] = useState('')
  const [content, setContent] = useState('')
  const [isShared, setIsShared] = useState(false)
  const [category, setCategory] = useState('')
  const [error, setError] = useState('')
  const [tab, setTab] = useState('my')

  useEffect(() => {
    loadNotes()
  }, [flat])

  const loadNotes = async () => {
    api.getMyNotes().then(setMyNotes).catch(() => {})
    if (flat?.id) api.getSharedNotes(flat.id).then(setSharedNotes).catch(() => {})
  }

  const handleAdd = async (e) => {
    e.preventDefault()
    setError('')
    try {
      await api.createNote({ title, content, isShared, category })
      await loadNotes()
      setShowAdd(false)
      setTitle(''); setContent(''); setIsShared(false); setCategory('')
    } catch (err) { setError(err.message) }
  }

  const handleDelete = async (id) => {
    if (!confirm('Delete this note?')) return
    await api.deleteNote(id)
    await loadNotes()
  }

  const notes = tab === 'my' ? myNotes : sharedNotes

  return (
    <div>
      <PageHeader
        title="Notes"
        subtitle="Personal reminders and shared notes for your flat"
        icon={StickyNote}
        actionLabel={showAdd ? 'Cancel' : 'New Note'}
        actionIcon={showAdd ? X : Plus}
        onAction={() => setShowAdd(!showAdd)}
      />

      <ErrorMessage message={error} />

      <TabSwitcher
        tabs={[
          { key: 'my', label: 'My Notes' },
          { key: 'shared', label: 'Shared Notes' }
        ]}
        activeTab={tab}
        onTabChange={setTab}
      />

      {showAdd && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <form onSubmit={handleAdd}>
            <div className="form-group">
              <label>Title</label>
              <input value={title} onChange={e => setTitle(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Content</label>
              <textarea rows={3} value={content} onChange={e => setContent(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Category</label>
              <input value={category} onChange={e => setCategory(e.target.value)} placeholder="e.g. Shopping, Reminder" />
            </div>
            <div className="form-group">
              <label>
                <input type="checkbox" checked={isShared} onChange={e => setIsShared(e.target.checked)} style={{ width: 'auto', marginRight: '0.5rem' }} />
                Share with flatmates
              </label>
            </div>
            <button className="btn" type="submit"><Plus size={16} /> Save Note</button>
          </form>
        </div>
      )}

      <div className="item-list">
        {notes.length === 0 && <EmptyState message={tab === 'my' ? 'No notes yet. Create your first one!' : 'No shared notes yet.'} icon={StickyNote} />}
        {notes.map(note => (
          <div className="item-row" key={note.id}>
            <div className="item-info">
              <div className="row-icon"><FileText size={20} /></div>
              <div>
              <h4>{note.title}</h4>
              <p>{note.content.substring(0, 80)}{note.content.length > 80 ? '...' : ''}</p>
              <p style={{ fontSize: '0.75rem', marginTop: '0.2rem' }}>
                {note.category && <span className="tag tag-blue" style={{ marginRight: '0.5rem' }}>{note.category}</span>}
                {new Date(note.createdDate).toLocaleDateString()}
                {note.isShared && <span className="tag tag-green" style={{ marginLeft: '0.5rem' }}>Shared</span>}
              </p>
              </div>
            </div>
            {tab === 'my' && (
              <button className="btn btn-sm btn-danger" onClick={() => handleDelete(note.id)}><Trash2 size={15} /> Delete</button>
            )}
          </div>
        ))}
      </div>
    </div>
  )
}
