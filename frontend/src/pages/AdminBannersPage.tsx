import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminBannersPage.css'

interface Banner {
  id: string
  title: string
  imageUrl: string
  redirectUrl?: string
  sortOrder: number
  startDate?: string
  endDate?: string
  isActive: boolean
  createdAt: string
  updatedAt: string
}

export function AdminBannersPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [banners, setBanners] = useState<Banner[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [editingBanner, setEditingBanner] = useState<Banner | null>(null)
  const [filter, setFilter] = useState<'all' | 'active' | 'inactive'>('all')
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [formData, setFormData] = useState({
    title: '',
    redirectUrl: '',
    sortOrder: 0,
    startDate: '',
    endDate: '',
    isActive: true
  })
  const [imageFile, setImageFile] = useState<File | null>(null)

  const validateImageFile = (file: File) => {
    const ext = (file.name.split('.').pop() || '').toLowerCase()
    if (!['jpg', 'jpeg', 'png', 'webp', 'heic', 'heif'].includes(ext)) {
      setError('Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif')
      return false
    }
    if (file.size > 10 * 1024 * 1024) {
      setError('Файл слишком большой. Максимум 10MB')
      return false
    }
    return true
  }

  useEffect(() => {
    fetchBanners()
  }, [filter, currentPage])

  const fetchBanners = async () => {
    setLoading(true)
    try {
      const params = new URLSearchParams({
        page: currentPage.toString(),
        pageSize: '20'
      })

      if (filter !== 'all') {
        params.set('isActive', filter === 'active' ? 'true' : 'false')
      }

      const response = await fetch(`/api/admin/banners?${params}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setBanners(Array.isArray(data) ? data : [])
        setTotalPages(1) // API doesn't return pagination info yet
      } else {
        setError('Failed to load banners')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!hasPermission(2)) {
      setError('You do not have permission to manage banners')
      return
    }

    if (!editingBanner && !imageFile) {
      setError('Выберите изображение баннера')
      return
    }

    const url = editingBanner 
      ? `/api/admin/banners/${editingBanner.id}`
      : '/api/admin/banners'
    
    const method = editingBanner ? 'PUT' : 'POST'

    try {
      const fd = new FormData()
      fd.append('title', formData.title)
      fd.append('redirectUrl', formData.redirectUrl)
      fd.append('sortOrder', String(formData.sortOrder || 0))
      fd.append('isActive', String(!!formData.isActive))
      if (formData.startDate) fd.append('startDate', new Date(formData.startDate).toISOString())
      if (formData.endDate) fd.append('endDate', new Date(formData.endDate).toISOString())
      if (imageFile) fd.append('image', imageFile)

      const response = await fetch(url, {
        method,
        headers: {
          ...getAuthHeaders()
        },
        body: fd
      })

      if (response.ok) {
        setShowForm(false)
        setEditingBanner(null)
        setFormData({
          title: '',
          redirectUrl: '',
          sortOrder: 0,
          startDate: '',
          endDate: '',
          isActive: true
        })
        setImageFile(null)
        fetchBanners()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to save banner')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleEdit = (banner: Banner) => {
    setEditingBanner(banner)
    setFormData({
      title: banner.title,
      redirectUrl: banner.redirectUrl || '',
      sortOrder: banner.sortOrder,
      startDate: banner.startDate ? new Date(banner.startDate).toISOString().slice(0, 16) : '',
      endDate: banner.endDate ? new Date(banner.endDate).toISOString().slice(0, 16) : '',
      isActive: banner.isActive
    })
    setImageFile(null)
    setShowForm(true)
  }

  const handleDelete = async (bannerId: string) => {
    if (!hasPermission(2)) {
      setError('You do not have permission to delete banners')
      return
    }

    if (!confirm('Are you sure you want to delete this banner?')) return

    try {
      const response = await fetch(`/api/admin/banners/${bannerId}`, {
        method: 'DELETE',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchBanners()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to delete banner')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleCancel = () => {
    setShowForm(false)
    setEditingBanner(null)
    setFormData({
      title: '',
      redirectUrl: '',
      sortOrder: 0,
      startDate: '',
      endDate: '',
      isActive: true
    })
    setImageFile(null)
  }

  const toggleFilter = (newFilter: 'all' | 'active' | 'inactive') => {
    setFilter(newFilter)
    setCurrentPage(1)
  }

  if (loading) {
    return <div className="admin-loading">Loading banners...</div>
  }

  return (
    <div className="admin-banners">
      <div className="admin-banners-header">
        <h1>Banners Management</h1>
        {hasPermission(2) && (
          <button 
            className="btn-add"
            onClick={() => setShowForm(true)}
          >
            Add New Banner
          </button>
        )}
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="filter-tabs">
        <button
          className={`filter-tab ${filter === 'all' ? 'active' : ''}`}
          onClick={() => toggleFilter('all')}
        >
          All Banners
        </button>
        <button
          className={`filter-tab ${filter === 'active' ? 'active' : ''}`}
          onClick={() => toggleFilter('active')}
        >
          Active
        </button>
        <button
          className={`filter-tab ${filter === 'inactive' ? 'active' : ''}`}
          onClick={() => toggleFilter('inactive')}
        >
          Inactive
        </button>
      </div>

      {showForm && hasPermission(2) && (
        <div className="admin-banner-form">
          <h3>{editingBanner ? 'Edit Banner' : 'Add New Banner'}</h3>
          <form onSubmit={handleSubmit}>
            <div className="form-grid">
              <div className="form-group">
                <label>Title *</label>
                <input
                  type="text"
                  value={formData.title}
                  onChange={(e) => setFormData({...formData, title: e.target.value})}
                  required
                />
              </div>
              
              <div className="form-group">
                <label>Image *</label>
                <input
                  type="file"
                  accept=".jpg,.jpeg,.png,.webp,.heic,.heif,image/jpeg,image/png,image/webp,image/heic,image/heif"
                  onChange={(e) => {
                    setError('')
                    const f = e.target.files?.[0]
                    if (!f) {
                      setImageFile(null)
                      return
                    }
                    if (!validateImageFile(f)) {
                      setImageFile(null)
                      e.currentTarget.value = ''
                      return
                    }
                    setImageFile(f)
                  }}
                />
                {editingBanner && (
                  <div style={{ marginTop: 8, color: 'var(--text-muted)', fontSize: 12 }}>
                    Если не выбрать файл — останется текущее изображение
                  </div>
                )}
                {editingBanner?.imageUrl && (
                  <div style={{ marginTop: 8 }}>
                    <img src={editingBanner.imageUrl} alt="preview" style={{ width: 160, height: 60, objectFit: 'cover', borderRadius: 8, border: '1px solid var(--border)' }} />
                  </div>
                )}
              </div>
              
              <div className="form-group">
                <label>Redirect URL</label>
                <input
                  type="url"
                  value={formData.redirectUrl}
                  onChange={(e) => setFormData({...formData, redirectUrl: e.target.value})}
                  placeholder="https://example.com"
                />
              </div>
              
              <div className="form-group">
                <label>Sort Order</label>
                <input
                  type="number"
                  value={formData.sortOrder}
                  onChange={(e) => setFormData({...formData, sortOrder: parseInt(e.target.value) || 0})}
                />
              </div>
              
              <div className="form-group">
                <label>Start Date</label>
                <input
                  type="datetime-local"
                  value={formData.startDate}
                  onChange={(e) => setFormData({...formData, startDate: e.target.value})}
                />
              </div>
              
              <div className="form-group">
                <label>End Date</label>
                <input
                  type="datetime-local"
                  value={formData.endDate}
                  onChange={(e) => setFormData({...formData, endDate: e.target.value})}
                />
              </div>
              
              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={formData.isActive}
                    onChange={(e) => setFormData({...formData, isActive: e.target.checked})}
                  />
                  Active
                </label>
              </div>
            </div>
            
            <div className="form-actions">
              <button type="submit" className="btn-save">
                {editingBanner ? 'Update' : 'Create'}
              </button>
              <button type="button" className="btn-cancel" onClick={handleCancel}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      <div className="admin-banners-list">
        {banners.length === 0 ? (
          <div className="admin-empty-state">
            <p>No banners found</p>
          </div>
        ) : (
          <div className="banners-grid">
            {banners.map(banner => (
              <div key={banner.id} className="banner-card">
                <div className="banner-image">
                  <img src={banner.imageUrl} alt={banner.title} />
                  <div className="banner-status">
                    <span className={`status-badge ${banner.isActive ? 'active' : 'inactive'}`}>
                      {banner.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </div>
                </div>
                
                <div className="banner-content">
                  <h3>{banner.title}</h3>
                  
                  {banner.redirectUrl && (
                    <p className="banner-redirect">
                      Redirects to: <a href={banner.redirectUrl} target="_blank" rel="noopener noreferrer">
                        {banner.redirectUrl}
                      </a>
                    </p>
                  )}
                  
                  <div className="banner-meta">
                    <span>Order: {banner.sortOrder}</span>
                    <span>•</span>
                    <span>Created: {new Date(banner.createdAt).toLocaleDateString()}</span>
                  </div>
                  
                  {(banner.startDate || banner.endDate) && (
                    <div className="banner-schedule">
                      {banner.startDate && (
                        <span>From: {new Date(banner.startDate).toLocaleDateString()}</span>
                      )}
                      {banner.endDate && (
                        <span>To: {new Date(banner.endDate).toLocaleDateString()}</span>
                      )}
                    </div>
                  )}
                  
                  {hasPermission(2) && (
                    <div className="banner-actions">
                      <button 
                        onClick={() => handleEdit(banner)}
                        className="btn-edit"
                      >
                        Edit
                      </button>
                      <button 
                        onClick={() => handleDelete(banner.id)}
                        className="btn-delete"
                      >
                        Delete
                      </button>
                    </div>
                  )}
                </div>
              </div>
            ))}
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
