import { Inbox } from '../icons.jsx'

/**
 * Reusable page header with optional icon, subtitle and action button.
 */
export function PageHeader({ title, subtitle, icon: Icon, actionLabel, actionIcon: ActionIcon, onAction, showAction = true }) {
  return (
    <div className="page-header">
      <div className="page-title">
        {Icon && <span className="title-icon"><Icon size={24} /></span>}
        <div>
          <h2>{title}</h2>
          {subtitle && <div className="page-subtitle">{subtitle}</div>}
        </div>
      </div>
      {showAction && actionLabel && (
        <button className="btn btn-sm" onClick={onAction}>
          {ActionIcon && <ActionIcon size={16} />}
          {actionLabel}
        </button>
      )}
    </div>
  )
}

/**
 * Error message display component.
 */
export function ErrorMessage({ message }) {
  if (!message) return null
  return <div className="error-msg">{message}</div>
}

/**
 * Loading spinner/message component.
 */
export function Loading({ message = 'Loading...' }) {
  return <p className="muted" style={{ textAlign: 'center', padding: '2rem' }}>{message}</p>
}

/**
 * Empty state component with icon.
 */
export function EmptyState({ message = 'No items yet.', icon: Icon = Inbox, children }) {
  return (
    <div className="empty-state">
      <div className="empty-icon"><Icon size={30} /></div>
      <p>{message}</p>
      {children}
    </div>
  )
}

/**
 * Requires flat membership - shows message if user hasn't joined a flat.
 */
export function RequireFlat({ flat, loading, children, featureName = 'this feature' }) {
  if (loading) return <Loading />
  if (!flat) {
    return (
      <div>
        <h2 style={{ textTransform: 'capitalize' }}>{featureName}</h2>
        <EmptyState message={`Join a flat first to use ${featureName}.`} />
      </div>
    )
  }
  return children
}

/**
 * Tab switcher component.
 */
export function TabSwitcher({ tabs, activeTab, onTabChange }) {
  return (
    <div className="tab-switcher">
      {tabs.map(tab => (
        <button
          key={tab.key}
          className={activeTab === tab.key ? 'active' : ''}
          onClick={() => onTabChange(tab.key)}
        >
          {tab.label}
        </button>
      ))}
    </div>
  )
}

/**
 * Confirmation dialog wrapper for delete actions.
 */
export function ConfirmDelete({ onConfirm, children, message = 'Are you sure you want to delete this?' }) {
  const handleClick = () => {
    if (confirm(message)) onConfirm()
  }
  return <span onClick={handleClick}>{children}</span>
}
