import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { AuthProvider, useAuth } from './context/AuthContext.jsx'
import Login from './pages/Login.jsx'
import Register from './pages/Register.jsx'
import Dashboard from './pages/Dashboard.jsx'
import Expenses from './pages/Expenses.jsx'
import Notes from './pages/Notes.jsx'
import BorrowedItems from './pages/BorrowedItems.jsx'
import Budget from './pages/Budget.jsx'
import Flat from './pages/Flat.jsx'
import SettleUp from './pages/SettleUp.jsx'
import Profiles from './pages/Profiles.jsx'
import Navbar from './components/Navbar.jsx'

function ProtectedRoute({ children }) {
  const { user } = useAuth()
  return user ? children : <Navigate to="/login" />
}

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<Login />} />
          <Route path="/register" element={<Register />} />
          <Route path="/*" element={
            <ProtectedRoute>
              <div className="app-shell">
                <Navbar />
                <div className="main-content">
                  <Routes>
                    <Route path="/" element={<Dashboard />} />
                    <Route path="/flat" element={<Flat />} />
                    <Route path="/expenses" element={<Expenses />} />
                    <Route path="/settle-up" element={<SettleUp />} />
                    <Route path="/profiles" element={<Profiles />} />
                    <Route path="/notes" element={<Notes />} />
                    <Route path="/borrowed-items" element={<BorrowedItems />} />
                    <Route path="/budget" element={<Budget />} />
                  </Routes>
                </div>
              </div>
            </ProtectedRoute>
          } />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}

export default App
