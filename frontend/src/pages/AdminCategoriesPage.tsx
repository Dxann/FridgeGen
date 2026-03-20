import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminCategoriesPage.css'

interface Category {
  id: string
  name: string
  description?: string
  iconUrl?: string
  displayOrder: number
  isCalorieCalculator: boolean
  recipesCount: number
}

export function AdminCategoriesPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [categories, setCategories] = useState<Category[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [editingCategory, setEditingCategory] = useState<Category | null>(null)
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    iconUrl: '',
    displayOrder: 0,
    isCalorieCalculator: false
  })

  useEffect(() => {
    fetchCategories()
  }, [])

  const fetchCategories = async () => {
    try {
      const response = await fetch('/api/admin/categories', {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setCategories(data)
      } else {
        setError('Failed to load categories')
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
      setError('You do not have permission to manage categories')
      return
    }

    const url = editingCategory 
      ? `/api/admin/categories/${editingCategory.id}`
      : '/api/admin/categories'
    
    const method = editingCategory ? 'PUT' : 'POST'

    try {
      const response = await fetch(url, {
        method,
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify(formData)
      })

      if (response.ok) {
        setShowForm(false)
        setEditingCategory(null)
        setFormData({
          name: '',
          description: '',
          iconUrl: '',
          displayOrder: 0,
          isCalorieCalculator: false
        })
        fetchCategories()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to save category')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleEdit = (category: Category) => {
    setEditingCategory(category)
    setFormData({
      name: category.name,
      description: category.description || '',
      iconUrl: category.iconUrl || '',
      displayOrder: category.displayOrder,
      isCalorieCalculator: category.isCalorieCalculator
    })
    setShowForm(true)
  }

  const handleDelete = async (categoryId: string) => {
    if (!hasPermission(2)) {
      setError('You do not have permission to delete categories')
      return
    }

    if (!confirm('Are you sure you want to delete this category?')) return

    try {
      const response = await fetch(`/api/admin/categories/${categoryId}`, {
        method: 'DELETE',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchCategories()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to delete category')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleCancel = () => {
    setShowForm(false)
    setEditingCategory(null)
    setFormData({
      name: '',
      description: '',
      iconUrl: '',
      displayOrder: 0,
      isCalorieCalculator: false
    })
  }

  if (loading) {
    return <div className="admin-loading">Loading categories...</div>
  }

  return (
    <div className="admin-categories">
      <div className="admin-categories-header">
        <h1>Categories Management</h1>
        {hasPermission(2) && (
          <button 
            className="btn-add"
            onClick={() => setShowForm(true)}
          >
            Add New Category
          </button>
        )}
      </div>

      {error && <div className="admin-error">{error}</div>}

      {showForm && hasPermission(2) && (
        <div className="admin-category-form">
          <h3>{editingCategory ? 'Edit Category' : 'Add New Category'}</h3>
          <form onSubmit={handleSubmit}>
            <div className="form-grid">
              <div className="form-group">
                <label>Name *</label>
                <input
                  type="text"
                  value={formData.name}
                  onChange={(e) => setFormData({...formData, name: e.target.value})}
                  required
                />
              </div>
              
              <div className="form-group">
                <label>Description</label>
                <textarea
                  value={formData.description}
                  onChange={(e) => setFormData({...formData, description: e.target.value})}
                  rows={3}
                />
              </div>
              
              <div className="form-group">
                <label>Icon URL</label>
                <input
                  type="text"
                  value={formData.iconUrl}
                  onChange={(e) => setFormData({...formData, iconUrl: e.target.value})}
                  placeholder="/icons/categories/breakfast.svg"
                />
              </div>
              
              <div className="form-group">
                <label>Display Order</label>
                <input
                  type="number"
                  value={formData.displayOrder}
                  onChange={(e) => setFormData({...formData, displayOrder: parseInt(e.target.value) || 0})}
                />
              </div>
              
              <div className="form-group">
                <label className="checkbox-label">
                  <input
                    type="checkbox"
                    checked={formData.isCalorieCalculator}
                    onChange={(e) => setFormData({...formData, isCalorieCalculator: e.target.checked})}
                  />
                  Calorie Calculator Category
                </label>
              </div>
            </div>
            
            <div className="form-actions">
              <button type="submit" className="btn-save">
                {editingCategory ? 'Update' : 'Create'}
              </button>
              <button type="button" className="btn-cancel" onClick={handleCancel}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      <div className="admin-categories-list">
        {categories.length === 0 ? (
          <div className="admin-empty-state">
            <p>No categories found</p>
          </div>
        ) : (
          <div className="categories-grid">
            {categories.map(category => (
              <div key={category.id} className="category-card">
                <div className="category-header">
                  <div className="category-icon">
                    {category.iconUrl ? <img src={category.iconUrl} alt={category.name} /> : '📂'}
                  </div>
                  <div className="category-info">
                    <h3>{category.name}</h3>
                    {category.isCalorieCalculator && (
                      <span className="special-badge">Calorie</span>
                    )}
                  </div>
                </div>
                
                {category.description && (
                  <p className="category-description">{category.description}</p>
                )}
                
                <div className="category-stats">
                  <span>{category.recipesCount} recipes</span>
                  <span>Order: {category.displayOrder}</span>
                </div>
                
                {hasPermission(2) && (
                  <div className="category-actions">
                    <button 
                      onClick={() => handleEdit(category)}
                      className="btn-edit"
                    >
                      Edit
                    </button>
                    <button 
                      onClick={() => handleDelete(category.id)}
                      className="btn-delete"
                      disabled={category.recipesCount > 0}
                    >
                      Delete
                    </button>
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}
