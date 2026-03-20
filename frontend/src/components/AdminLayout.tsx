import { useState } from 'react'
import { Outlet, Link, useNavigate, useLocation } from 'react-router-dom'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminLayout.css'

export function AdminLayout() {
  const { adminInfo, logout, hasPermission } = useAdminAuth()
  const [sidebarOpen, setSidebarOpen] = useState(true)
  const navigate = useNavigate()
  const location = useLocation()

  const handleLogout = async () => {
    try {
      await fetch('/api/admin/auth/logout', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...useAdminAuth().getAuthHeaders()
        }
      })
    } catch (error) {
      console.error('Logout error:', error)
    }
    logout()
  }

  const menuItems = [
    { path: '/hide/admin/dashboard', label: 'Панель управления', icon: '📊' },
    { path: '/hide/admin/recipes', label: 'Рецепты', icon: '🍽️', permission: 1 },
    { path: '/hide/admin/categories', label: 'Категории', icon: '📂', permission: 2 },
    { path: '/hide/admin/products', label: 'Продукты', icon: '🥘', permission: 2 },
    { path: '/hide/admin/banners', label: 'Баннеры', icon: '🎨', permission: 2 },
    { path: '/hide/admin/users', label: 'Пользователи', icon: '👥', permission: 4 },
    { path: '/hide/admin/settings', label: 'Настройки', icon: '⚙️', permission: 8 },
    { path: '/hide/admin/notifications', label: 'Уведомления', icon: '🔔' },
  ]

  const filteredMenuItems = menuItems.filter(item => 
    !item.permission || hasPermission(item.permission)
  )

  return (
    <div className="admin-layout">
      <header className="admin-header">
        <div className="admin-header-left">
          <button 
            className="admin-sidebar-toggle"
            onClick={() => setSidebarOpen(!sidebarOpen)}
          >
            ☰
          </button>
          <h1>Панель администратора CookGen</h1>
        </div>
        <div className="admin-header-right">
          <span className="admin-user-info">
            Добро пожаловать, {adminInfo?.login}
          </span>
          <button onClick={handleLogout} className="admin-logout-button">
            Выйти
          </button>
        </div>
      </header>

      <div className="admin-body">
        <aside className={`admin-sidebar ${sidebarOpen ? 'open' : 'closed'}`}>
          <nav className="admin-nav">
            {filteredMenuItems.map(item => (
              <Link
                key={item.path}
                to={item.path}
                className={`admin-nav-item ${location.pathname === item.path ? 'active' : ''}`}
              >
                <span className="admin-nav-icon">{item.icon}</span>
                <span className="admin-nav-label">{item.label}</span>
              </Link>
            ))}
          </nav>
        </aside>

        <main className="admin-main">
          <div className="admin-content">
            <Outlet />
          </div>
        </main>
      </div>
    </div>
  )
}
