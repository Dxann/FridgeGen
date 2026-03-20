import { useState, useEffect } from 'react'
import { useNavigate, useLocation } from 'react-router-dom'

interface AdminInfo {
  adminId: string
  login: string
  permissions: number
}

export function useAdminAuth() {
  const [adminInfo, setAdminInfo] = useState<AdminInfo | null>(null)
  const [loading, setLoading] = useState(true)
  const navigate = useNavigate()
  const location = useLocation()

  useEffect(() => {
    const token = localStorage.getItem('adminToken')
    const storedAdminInfo = localStorage.getItem('adminInfo')

    if (token && storedAdminInfo) {
      try {
        const admin = JSON.parse(storedAdminInfo)
        setAdminInfo(admin)
      } catch {
        logout()
      }
    }
    setLoading(false)
  }, [])

  const login = (token: string, admin: AdminInfo) => {
    localStorage.setItem('adminToken', token)
    localStorage.setItem('adminInfo', JSON.stringify(admin))
    setAdminInfo(admin)
  }

  const logout = () => {
    localStorage.removeItem('adminToken')
    localStorage.removeItem('adminInfo')
    setAdminInfo(null)
    navigate('/hide/admin/login')
  }

  const hasPermission = (permission: number) => {
    return adminInfo && (adminInfo.permissions & permission) === permission
  }

  const getAuthHeaders = (): Record<string, string> => {
    const token = localStorage.getItem('adminToken')
    return token ? { Authorization: `Bearer ${token}` } : {}
  }

  return {
    adminInfo,
    loading,
    login,
    logout,
    hasPermission,
    getAuthHeaders,
    isAuthenticated: !!adminInfo
  }
}
