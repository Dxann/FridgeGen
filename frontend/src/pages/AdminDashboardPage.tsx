import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminDashboardPage.css'

interface DashboardStats {
  totalUsers: number
  totalRecipes: number
  pendingRecipes: number
  publishedRecipes: number
  bannedUsers: number
  totalLikes: number
  recentRegistrations: number
  recentRecipes: number
  recentLikes: number
}

export function AdminDashboardPage() {
  const { getAuthHeaders } = useAdminAuth()
  const [stats, setStats] = useState<DashboardStats | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  useEffect(() => {
    fetchStats()
  }, [])

  const fetchStats = async () => {
    try {
      const response = await fetch('/api/admin/dashboard/stats', {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setStats(data)
      } else {
        setError('Failed to load dashboard stats')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  if (loading) {
    return <div className="admin-loading">Loading dashboard...</div>
  }

  if (error) {
    return <div className="admin-error">{error}</div>
  }

  if (!stats) {
    return <div className="admin-error">No data available</div>
  }

  const statCards = [
    { label: 'Total Users', value: stats.totalUsers, icon: '👥', color: '#4CAF50' },
    { label: 'Total Recipes', value: stats.totalRecipes, icon: '🍽️', color: '#2196F3' },
    { label: 'Pending Recipes', value: stats.pendingRecipes, icon: '⏳', color: '#FF9800' },
    { label: 'Published Recipes', value: stats.publishedRecipes, icon: '✅', color: '#4CAF50' },
    { label: 'Banned Users', value: stats.bannedUsers, icon: '🚫', color: '#F44336' },
    { label: 'Total Likes', value: stats.totalLikes, icon: '❤️', color: '#E91E63' },
  ]

  const activityCards = [
    { label: 'New Users (7 days)', value: stats.recentRegistrations, icon: '👤', color: '#9C27B0' },
    { label: 'New Recipes (7 days)', value: stats.recentRecipes, icon: '📝', color: '#00BCD4' },
    { label: 'New Likes (7 days)', value: stats.recentLikes, icon: '💕', color: '#FF5722' },
  ]

  return (
    <div className="admin-dashboard">
      <div className="admin-dashboard-header">
        <h1>Dashboard</h1>
        <p>Overview of your CookGen platform</p>
      </div>

      <div className="admin-stats-grid">
        {statCards.map((card, index) => (
          <div key={index} className="admin-stat-card" style={{ borderLeftColor: card.color }}>
            <div className="admin-stat-icon" style={{ backgroundColor: card.color }}>
              {card.icon}
            </div>
            <div className="admin-stat-content">
              <div className="admin-stat-value">{card.value.toLocaleString()}</div>
              <div className="admin-stat-label">{card.label}</div>
            </div>
          </div>
        ))}
      </div>

      <div className="admin-dashboard-section">
        <h2>Recent Activity (Last 7 Days)</h2>
        <div className="admin-activity-grid">
          {activityCards.map((card, index) => (
            <div key={index} className="admin-activity-card" style={{ borderLeftColor: card.color }}>
              <div className="admin-activity-icon" style={{ backgroundColor: card.color }}>
                {card.icon}
              </div>
              <div className="admin-activity-content">
                <div className="admin-activity-value">{card.value.toLocaleString()}</div>
                <div className="admin-activity-label">{card.label}</div>
              </div>
            </div>
          ))}
        </div>
      </div>

      <div className="admin-dashboard-section">
        <h2>Quick Actions</h2>
        <div className="admin-quick-actions">
          {stats.pendingRecipes > 0 && (
            <a href="/hide/admin/recipes?status=pending" className="admin-action-card admin-action-urgent">
              <div className="admin-action-icon">⚠️</div>
              <div className="admin-action-content">
                <div className="admin-action-title">Review Pending Recipes</div>
                <div className="admin-action-description">{stats.pendingRecipes} recipes waiting for approval</div>
              </div>
            </a>
          )}
          
          <a href="/hide/admin/recipes" className="admin-action-card">
            <div className="admin-action-icon">🍽️</div>
            <div className="admin-action-content">
              <div className="admin-action-title">Manage Recipes</div>
              <div className="admin-action-description">View and moderate all recipes</div>
            </div>
          </a>

          <a href="/hide/admin/users" className="admin-action-card">
            <div className="admin-action-icon">👥</div>
            <div className="admin-action-content">
              <div className="admin-action-title">Manage Users</div>
              <div className="admin-action-description">View and manage user accounts</div>
            </div>
          </a>

          <a href="/hide/admin/settings" className="admin-action-card">
            <div className="admin-action-icon">⚙️</div>
            <div className="admin-action-content">
              <div className="admin-action-title">Site Settings</div>
              <div className="admin-action-description">Configure platform settings</div>
            </div>
          </a>
        </div>
      </div>
    </div>
  )
}
