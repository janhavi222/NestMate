import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext.jsx'
import { api } from '../services/api.js'
import { Boxes, Mail, Lock, Receipt, Users, PiggyBank } from '../icons.jsx'

export default function Login() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
    try {
      const result = await api.login({ email, password })
      login(result)
      navigate('/')
    } catch (err) {
      setError(err.message || 'Login failed')
    }
  }

  return (
    <div className="auth-container">
      <div className="auth-visual">
        <div className="visual-content">
          <div className="visual-brand"><Boxes size={36} /> NestMate</div>
          <h1>Shared living,<br />beautifully simplified.</h1>
          <p>Split expenses, track budgets, and stay in sync with your flatmates — all in one place.</p>
          <div className="feature-list">
            <div className="feature-item"><span className="feat-icon"><Receipt size={20} /></span> Split bills fairly & automatically</div>
            <div className="feature-item"><span className="feat-icon"><PiggyBank size={20} /></span> Track budgets in real time</div>
            <div className="feature-item"><span className="feat-icon"><Users size={20} /></span> Settle up with zero awkwardness</div>
          </div>
        </div>
      </div>

      <div className="auth-form-side">
        <div className="auth-card">
          <div className="auth-mobile-brand"><Boxes size={26} /> NestMate</div>
          <h2>Welcome back</h2>
          <p className="auth-sub">Sign in to continue to your dashboard.</p>
          {error && <div className="error-msg"><Lock size={16} /> {error}</div>}
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Email</label>
              <div className="input-with-icon">
                <Mail size={18} className="input-icon" />
                <input type="email" value={email} onChange={e => setEmail(e.target.value)} placeholder="you@example.com" required />
              </div>
            </div>
            <div className="form-group">
              <label>Password</label>
              <div className="input-with-icon">
                <Lock size={18} className="input-icon" />
                <input type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="••••••••" required />
              </div>
            </div>
            <button className="btn" type="submit">Sign In</button>
          </form>
          <p className="auth-link">
            Don't have an account? <Link to="/register">Create one</Link>
          </p>
        </div>
      </div>
    </div>
  )
}
