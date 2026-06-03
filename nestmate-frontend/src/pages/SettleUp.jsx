import { useState, useEffect } from 'react'
import { api } from '../services/api.js'
import { PageHeader, EmptyState } from '../components/shared.jsx'
import { ArrowLeftRight, Wallet, X, ArrowRight, Scale, CheckCircle2, History } from '../icons.jsx'

export default function SettleUp() {
  const [flat, setFlat] = useState(null)
  const [balances, setBalances] = useState(null)
  const [settlements, setSettlements] = useState([])
  const [showPay, setShowPay] = useState(false)
  const [payTo, setPayTo] = useState('')
  const [payAmount, setPayAmount] = useState('')
  const [payNote, setPayNote] = useState('')
  const [payMethod, setPayMethod] = useState('Cash')
  const [upiVpa, setUpiVpa] = useState('')
  const [error, setError] = useState('')

  useEffect(() => {
    loadData()
  }, [])

  const loadData = async () => {
    const f = await api.getMyFlat().catch(() => null)
    setFlat(f)
    if (f?.id) {
      api.getBalances(f.id).then(setBalances).catch(() => {})
      api.getFlatSettlements(f.id).then(setSettlements).catch(() => {})
    }
  }

  const handlePay = async (e) => {
    e.preventDefault()
    setError('')
    const finalNote = payNote.trim()
      ? `${payNote.trim()} (${payMethod})`
      : `${payMethod} payment`
    try {
      await api.settleUp({ paidToUserId: parseInt(payTo), amount: parseFloat(payAmount), note: finalNote })
      await loadData()
      setShowPay(false)
      setPayTo(''); setPayAmount(''); setPayNote(''); setPayMethod('Cash'); setUpiVpa('')
    } catch (err) { setError(err.message) }
  }

  const quickPay = (fromId, toId, amount) => {
    setPayTo(String(toId))
    setPayAmount(String(amount))
    setPayNote('Settle up')
    setPayMethod('Cash')
    setUpiVpa('')
    setShowPay(true)
  }

  const payeeName = flat?.members?.find(m => String(m.id) === String(payTo))?.name || 'Payee'

  const openUpiApp = (scheme) => {
    setError('')
    if (!upiVpa.trim()) { setError("Enter the payee's UPI ID first."); return }
    if (!payAmount || parseFloat(payAmount) <= 0) { setError('Enter a valid amount first.'); return }
    const params = new URLSearchParams({
      pa: upiVpa.trim(),
      pn: payeeName,
      am: parseFloat(payAmount).toFixed(2),
      cu: 'INR',
      tn: payNote.trim() || 'NestMate settle up',
    })
    window.location.href = `${scheme}?${params.toString()}`
  }

  if (!flat) {
    return <div><h2>Settle Up</h2><p style={{ color: '#6b7280', marginTop: '1rem' }}>Join a flat first.</p></div>
  }

  return (
    <div>
      <PageHeader
        title="Settle Up"
        subtitle="See who owes whom and record payments"
        icon={ArrowLeftRight}
        actionLabel={showPay ? 'Cancel' : 'Pay Someone'}
        actionIcon={showPay ? X : Wallet}
        onAction={() => setShowPay(!showPay)}
      />

      {error && <div className="error-msg">{error}</div>}

      {showPay && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <h3>Make a Payment</h3>
          <form onSubmit={handlePay}>
            <div className="form-group">
              <label>Pay To</label>
              <select value={payTo} onChange={e => setPayTo(e.target.value)} required>
                <option value="">Select person</option>
                {flat.members?.map(m => (
                  <option key={m.id} value={m.id}>{m.name}</option>
                ))}
              </select>
            </div>
            <div className="form-group">
              <label>Amount (₹)</label>
              <input type="number" step="0.01" value={payAmount} onChange={e => setPayAmount(e.target.value)} required />
            </div>
            <div className="form-group">
              <label>Payment Method</label>
              <select value={payMethod} onChange={e => setPayMethod(e.target.value)}>
                <option>Cash</option>
                <option>UPI</option>
                <option>Debit Card</option>
                <option>Credit Card</option>
                <option>Net Banking</option>
              </select>
            </div>
            <div className="form-group">
              <label>Note (optional)</label>
              <input value={payNote} onChange={e => setPayNote(e.target.value)} placeholder="e.g. Rent share" />
            </div>

            {payMethod === 'UPI' && (
              <div style={{ border: '1px solid var(--border)', borderRadius: 12, padding: '1rem', marginBottom: '1rem', background: 'var(--surface-2)' }}>
                <div className="form-group" style={{ marginBottom: '0.75rem' }}>
                  <label>Payee UPI ID (VPA)</label>
                  <input value={upiVpa} onChange={e => setUpiVpa(e.target.value)} placeholder="e.g. name@okhdfcbank" />
                </div>
                <p style={{ fontSize: '0.82rem', color: 'var(--text-muted)', marginBottom: '0.6rem' }}>
                  Opens a payment of ₹{payAmount ? parseFloat(payAmount).toFixed(2) : '0.00'} to {payeeName}. Tap on your phone to launch the UPI app.
                </p>
                <div style={{ display: 'flex', flexWrap: 'wrap', gap: '0.5rem' }}>
                  <button type="button" className="btn btn-sm" onClick={() => openUpiApp('upi://pay')}>Any UPI app</button>
                  <button type="button" className="btn btn-sm btn-secondary" onClick={() => openUpiApp('tez://upi/pay')}>Google Pay</button>
                  <button type="button" className="btn btn-sm btn-secondary" onClick={() => openUpiApp('phonepe://pay')}>PhonePe</button>
                  <button type="button" className="btn btn-sm btn-secondary" onClick={() => openUpiApp('paytmmp://pay')}>Paytm</button>
                </div>
                <p style={{ fontSize: '0.76rem', color: 'var(--text-muted)', marginTop: '0.6rem' }}>
                  "Any UPI app" shows every UPI app installed on your device. After paying, return here and tap "Confirm Payment" to record it.
                </p>
              </div>
            )}

            <button className="btn" type="submit"><CheckCircle2 size={16} /> Confirm Payment</button>
          </form>
        </div>
      )}

      {/* Who owes whom */}
      {balances?.simplification?.length > 0 && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <h3 className="flex-center"><ArrowRight size={18} color="#2563eb" /> Who Owes Whom</h3>
          <div className="item-list" style={{ marginTop: '1rem' }}>
            {balances.simplification.map((s, i) => (
              <div className="item-row" key={i}>
                <div className="item-info">
                  <h4>{s.fromUserName} owes {s.toUserName}</h4>
                  <p style={{ fontSize: '1.1rem', fontWeight: '600', color: '#ef4444' }}>₹{s.amount}</p>
                </div>
                <button className="btn btn-sm" onClick={() => quickPay(s.fromUserId, s.toUserId, s.amount)}>
                  Settle
                </button>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Net balances */}
      {balances?.balances?.length > 0 && (
        <div className="card" style={{ marginBottom: '1.5rem' }}>
          <h3 className="flex-center"><Scale size={18} color="#0f766e" /> Net Balances</h3>
          <div className="item-list" style={{ marginTop: '1rem' }}>
            {balances.balances.map(b => (
              <div className="item-row" key={b.userId}>
                <div className="item-info">
                  <h4>{b.userName}</h4>
                </div>
                <span style={{
                  fontSize: '1.1rem', fontWeight: '700',
                  color: b.netBalance >= 0 ? '#10b981' : '#ef4444'
                }}>
                  {b.netBalance >= 0 ? '+' : ''}₹{b.netBalance.toFixed(2)}
                </span>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Settlement history */}
      <div className="card">
        <h3 className="flex-center"><History size={18} color="#2563eb" /> Payment History</h3>
        <div className="item-list" style={{ marginTop: '1rem' }}>
          {settlements.length === 0 && <EmptyState message="No payments recorded yet." icon={Wallet} />}
          {settlements.map(s => (
            <div className="item-row" key={s.id}>
              <div className="item-info">
                <h4>{s.paidByUserName} paid {s.paidToUserName}</h4>
                <p>{s.note} • {new Date(s.createdDate).toLocaleDateString()}</p>
              </div>
              <span className="tag tag-green">₹{s.amount}</span>
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}
