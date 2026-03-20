import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminUsersPage.css'

interface User {
  id: string
  userName: string
  displayName?: string
  email: string
  avatarUrl?: string
  bio?: string
  isBanned: boolean
  isDeleted: boolean
  createdAt: string
  lastLoginAt?: string
  recipesCount: number
  likesCount: number
  followersCount: number
  subscriptionsCount: number
}

export function AdminUsersPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [users, setUsers] = useState<User[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [search, setSearch] = useState('')
  const [filter, setFilter] = useState<'all' | 'banned' | 'active'>('all')
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)

  useEffect(() => {
    fetchUsers()
  }, [search, filter, currentPage])

  const fetchUsers = async () => {
    setLoading(true)
    try {
      const params = new URLSearchParams({
        page: currentPage.toString(),
        pageSize: '20'
      })

      if (search) {
        params.set('search', search)
      }

      if (filter !== 'all') {
        params.set('isBanned', filter === 'banned' ? 'true' : 'false')
      }

      const response = await fetch(`/api/admin/users?${params}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setUsers(data.users)
        setTotalPages(data.totalPages)
      } else {
        setError('Failed to load users')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  const handleBan = async (userId: string) => {
    if (!hasPermission(4)) {
      setError('You do not have permission to manage users')
      return
    }

    const reason = prompt('Please provide a reason for banning this user:')
    if (!reason) return

    try {
      const response = await fetch(`/api/admin/users/${userId}/ban`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({ reason })
      })

      if (response.ok) {
        fetchUsers()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to ban user')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleUnban = async (userId: string) => {
    if (!hasPermission(4)) {
      setError('You do not have permission to manage users')
      return
    }

    if (!confirm('Are you sure you want to unban this user?')) return

    try {
      const response = await fetch(`/api/admin/users/${userId}/unban`, {
        method: 'POST',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchUsers()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to unban user')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleDelete = async (userId: string) => {
    if (!hasPermission(4)) {
      setError('You do not have permission to delete users')
      return
    }

    if (!confirm('Are you sure you want to delete this user? This action cannot be undone.')) return

    try {
      const response = await fetch(`/api/admin/users/${userId}`, {
        method: 'DELETE',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchUsers()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to delete user')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault()
    setCurrentPage(1)
    fetchUsers()
  }

  const setFilterType = (newFilter: 'all' | 'banned' | 'active') => {
    setFilter(newFilter)
    setCurrentPage(1)
  }

  if (loading) {
    return <div className="admin-loading">Loading users...</div>
  }

  return (
    <div className="admin-users">
      <div className="admin-users-header">
        <h1>Users Management</h1>
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="users-controls">
        <form onSubmit={handleSearch} className="search-form">
          <input
            type="text"
            placeholder="Search users by name, email, or display name..."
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
            All Users
          </button>
          <button
            className={`filter-tab ${filter === 'active' ? 'active' : ''}`}
            onClick={() => setFilterType('active')}
          >
            Active
          </button>
          <button
            className={`filter-tab ${filter === 'banned' ? 'active' : ''}`}
            onClick={() => setFilterType('banned')}
          >
            Banned
          </button>
        </div>
      </div>

      <div className="admin-users-list">
        {users.length === 0 ? (
          <div className="admin-empty-state">
            <p>No users found</p>
          </div>
        ) : (
          <div className="users-table">
            <table>
              <thead>
                <tr>
                  <th>User</th>
                  <th>Email</th>
                  <th>Status</th>
                  <th>Stats</th>
                  <th>Joined</th>
                  <th>Last Login</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {users.map(user => (
                  <tr key={user.id} className={user.isBanned ? 'banned-user' : ''}>
                    <td className="user-info">
                      <div className="user-avatar">
                        {user.avatarUrl ? (
                          <img src={user.avatarUrl} alt={user.displayName || user.userName} />
                        ) : (
                          <div className="avatar-placeholder">
                            {(user.displayName || user.userName).charAt(0).toUpperCase()}
                          </div>
                        )}
                      </div>
                      <div className="user-details">
                        <div className="user-name">
                          {user.displayName || user.userName}
                        </div>
                        <div className="user-username">@{user.userName}</div>
                      </div>
                    </td>
                    <td className="user-email">{user.email}</td>
                    <td className="user-status">
                      <span className={`status-badge ${user.isBanned ? 'banned' : user.isDeleted ? 'deleted' : 'active'}`}>
                        {user.isDeleted ? 'Deleted' : user.isBanned ? 'Banned' : 'Active'}
                      </span>
                    </td>
                    <td className="user-stats">
                      <div className="stats-grid">
                        <span>🍽️ {user.recipesCount}</span>
                        <span>❤️ {user.likesCount}</span>
                        <span>👥 {user.followersCount}</span>
                        <span>🔔 {user.subscriptionsCount}</span>
                      </div>
                    </td>
                    <td className="user-joined">
                      {new Date(user.createdAt).toLocaleDateString()}
                    </td>
                    <td className="user-last-login">
                      {user.lastLoginAt 
                        ? new Date(user.lastLoginAt).toLocaleDateString()
                        : 'Never'
                      }
                    </td>
                    <td className="user-actions">
                      {hasPermission(4) && !user.isDeleted && (
                        <>
                          {user.isBanned ? (
                            <button 
                              onClick={() => handleUnban(user.id)}
                              className="btn-unban"
                            >
                              Unban
                            </button>
                          ) : (
                            <button 
                              onClick={() => handleBan(user.id)}
                              className="btn-ban"
                            >
                              Ban
                            </button>
                          )}
                          <button 
                            onClick={() => handleDelete(user.id)}
                            className="btn-delete"
                          >
                            Delete
                          </button>
                        </>
                      )}
                    </td>
                  </tr>
                ))}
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
