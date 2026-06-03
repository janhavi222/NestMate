import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../context/AuthContext.jsx'
import { api } from '../services/api.js'
import { Boxes, Mail, Lock, User, Sparkles, ShieldCheck, Zap } from '../icons.jsx'

export default function Register() {
  const [name, setName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const { login } = useAuth()
  const navigate = useNavigate()

  const handleSubmit = async (e) => {
    e.preventDefault()
    setError('')
    try {
      const result = await api.register({ name, email, password })
      login(result)
      navigate('/')
    } catch (err) {
      setError(err.message || 'Registration failed')
    }
  }

  return (
    <div className="auth-container">
      <div className="auth-visual">
        <div className="visual-content">
          <div className="visual-brand"><Boxes size={36} /> NestMate</div>
          <h1>Join your flat<br />in under a minute.</h1>
          <p>Create an account, set up your flat, and invite your flatmates with a single join code.</p>
          <div className="feature-list">
            <div className="feature-item"><span className="feat-icon"><Zap size={20} /></span> Lightning-fast setup</div>
            <div className="feature-item"><span className="feat-icon"><ShieldCheck size={20} /></span> Secure & private by design</div>
            <div className="feature-item"><span className="feat-icon"><Sparkles size={20} /></span> Free for your whole flat</div>
          </div>
        </div>
      </div>

      <div className="auth-form-side">
        <div className="auth-card">
          <div className="auth-mobile-brand"><Boxes size={26} /> NestMate</div>
          <h2>Create your account</h2>
          <p className="auth-sub">Start managing shared living the easy way.</p>
          {error && <div className="error-msg"><Lock size={16} /> {error}</div>}
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label>Full Name</label>
              <div className="input-with-icon">
                <User size={18} className="input-icon" />
                <input type="text" value={name} onChange={e => setName(e.target.value)} placeholder="Jane Doe" required />
              </div>
            </div>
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
                <input type="password" value={password} onChange={e => setPassword(e.target.value)} placeholder="Min. 6 characters" required minLength={6} />
              </div>
            </div>
            <button className="btn" type="submit">Create Account</button>
          </form>
          <p className="auth-link">
            Already have an account? <Link to="/login">Sign in</Link>
          </p>
        </div>
      </div>
    </div>
  )
}
