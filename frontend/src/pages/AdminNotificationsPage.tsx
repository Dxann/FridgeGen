import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminNotificationsPage.css'

interface Notification {
  id: string
  userId: string
  userName: string
  userDisplayName?: string
  title: string
  message: string
  isRead: boolean
  createdAt: string
}

export function AdminNotificationsPage() {
  const { getAuthHeaders } = useAdminAuth()
  const [notifications, setNotifications] = useState<Notification[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [filter, setFilter] = useState<'all' | 'read' | 'unread'>('all')
  const [search, setSearch] = useState('')
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)

  useEffect(() => {
    fetchNotifications()
  }, [filter, search, currentPage])

  const fetchNotifications = async () => {
    setLoading(true)
    try {
      const params = new URLSearchParams({
        page: currentPage.toString(),
        pageSize: '20'
      })

      if (filter !== 'all') {
        params.set('isRead', filter === 'read' ? 'true' : 'false')
      }

      if (search) {
        params.set('type', search)
      }

      const response = await fetch(`/api/admin/notifications?${params}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        if (Array.isArray(data)) {
          setNotifications(data)
          setTotalPages(1)
        } else {
          const list = Array.isArray(data.notifications) ? data.notifications : []
          setNotifications(list)
          if (typeof data.totalPages === 'number') {
            setTotalPages(data.totalPages)
          } else if (typeof data.totalCount === 'number') {
            setTotalPages(Math.max(1, Math.ceil(data.totalCount / 20)))
          } else {
            setTotalPages(1)
          }
        }
      } else {
        setError('Failed to load notifications')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  const handleMarkAsRead = async (notificationId: string) => {
    try {
      const response = await fetch(`/api/admin/notifications/${notificationId}/read`, {
        method: 'POST',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchNotifications()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to mark notification as read')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault()
    setCurrentPage(1)
    fetchNotifications()
  }

  const setFilterType = (newFilter: 'all' | 'read' | 'unread') => {
    setFilter(newFilter)
    setCurrentPage(1)
  }

  const getNotificationType = (title: string) => {
    if (title.toLowerCase().includes('recipe')) return 'recipe'
    if (title.toLowerCase().includes('ban')) return 'ban'
    if (title.toLowerCase().includes('unban')) return 'unban'
    if (title.toLowerCase().includes('published')) return 'published'
    if (title.toLowerCase().includes('rejected')) return 'rejected'
    return 'general'
  }

  const getNotificationIcon = (type: string) => {
    switch (type) {
      case 'recipe': return '🍽️'
      case 'ban': return '🚫'
      case 'unban': return '✅'
      case 'published': return '🎉'
      case 'rejected': return '❌'
      default: return '🔔'
    }
  }

  if (loading) {
    return <div className="admin-loading">Loading notifications...</div>
  }

  return (
    <div className="admin-notifications">
      <div className="admin-notifications-header">
        <h1>Notifications</h1>
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="notifications-controls">
        <form onSubmit={handleSearch} className="search-form">
          <input
            type="text"
            placeholder="Search notifications by title or message..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="search-input"
          />
          <button type="submit" className="btn-search">Search</button>
        </form>

        <div className="filter-tabs">
          <button
            className={`filter-tab ${filter === 'all' ? 'active' : ''}`}
            onClick={() => setFilterType('all')}
          >
            All Notifications
          </button>
          <button
            className={`filter-tab ${filter === 'unread' ? 'active' : ''}`}
            onClick={() => setFilterType('unread')}
          >
            Unread
          </button>
          <button
            className={`filter-tab ${filter === 'read' ? 'active' : ''}`}
            onClick={() => setFilterType('read')}
          >
            Read
          </button>
        </div>
      </div>

      <div className="admin-notifications-list">
        {notifications.length === 0 ? (
          <div className="admin-empty-state">
            <p>No notifications found</p>
          </div>
        ) : (
          <div className="notifications-table">
            <table>
              <thead>
                <tr>
                  <th>Type</th>
                  <th>Title</th>
                  <th>Message</th>
                  <th>User</th>
                  <th>Status</th>
                  <th>Date</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {notifications.map(notification => {
                  const type = getNotificationType(notification.title)
                  return (
                    <tr key={notification.id} className={notification.isRead ? 'read-notification' : 'unread-notification'}>
                      <td className="notification-type">
                        <span className="type-icon" title={type}>
                          {getNotificationIcon(type)}
                        </span>
                      </td>
                      <td className="notification-title">
                        {notification.title}
                      </td>
                      <td className="notification-message">
                        <div className="message-content">
                          {notification.message}
                        </div>
                      </td>
                      <td className="notification-user">
                        <div className="user-info">
                          <div className="user-name">
                            {notification.userDisplayName || notification.userName}
                          </div>
                          <div className="user-username">@{notification.userName}</div>
                        </div>
                      </td>
                      <td className="notification-status">
                        <span className={`status-badge ${notification.isRead ? 'read' : 'unread'}`}>
                          {notification.isRead ? 'Read' : 'Unread'}
                        </span>
                      </td>
                      <td className="notification-date">
                        <div className="date-info">
                          <div className="date">
                            {new Date(notification.createdAt).toLocaleDateString()}
                          </div>
                          <div className="time">
                            {new Date(notification.createdAt).toLocaleTimeString()}
                          </div>
                        </div>
                      </td>
                      <td className="notification-actions">
                        {!notification.isRead && (
                          <button 
                            onClick={() => handleMarkAsRead(notification.id)}
                            className="btn-mark-read"
                          >
                            Mark as Read
                          </button>
                        )}
                      </td>
                    </tr>
                  )
                })}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {totalPages > 1 && (
        <div className="admin-pagination">
          <button
            onClick={() => setCurrentPage(currentPage - 1)}
            disabled={currentPage === 1}
            className="pagination-btn"
          >
            Previous
          </button>
          
          <span className="pagination-info">
            Page {currentPage} of {totalPages}
          </span>
          
          <button
            onClick={() => setCurrentPage(currentPage + 1)}
            disabled={currentPage === totalPages}
            className="pagination-btn"
          >
            Next
          </button>
        </div>
      )}
    </div>
  )
}
