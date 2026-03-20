import { useState, useEffect } from 'react'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminProductsPage.css'

interface Product {
  id: string
  name: string
  unit: string
  iconUrl?: string
  recipesCount?: number
}

export function AdminProductsPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [showForm, setShowForm] = useState(false)
  const [editingProduct, setEditingProduct] = useState<Product | null>(null)
  const [search, setSearch] = useState('')
  const [currentPage, setCurrentPage] = useState(1)
  const [totalPages, setTotalPages] = useState(1)
  const [inlineEditingId, setInlineEditingId] = useState<string | null>(null)
  const [inlineFormData, setInlineFormData] = useState({
    name: '',
    unit: '',
    iconUrl: ''
  })
  const [formData, setFormData] = useState({
    name: '',
    unit: '',
    iconUrl: ''
  })

  useEffect(() => {
    const timeoutId = setTimeout(() => {
      fetchProducts()
    }, 300) // Debounce search

    return () => clearTimeout(timeoutId)
  }, [search, currentPage])

  const fetchProducts = async () => {
    setLoading(true)
    try {
      const params = new URLSearchParams({
        page: currentPage.toString(),
        pageSize: '20',
        ...(search && { search })
      })

      const response = await fetch(`/api/admin/products?${params}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setProducts(Array.isArray(data) ? data : [])
        setTotalPages(1) // API doesn't return pagination info yet
      } else {
        setError('Failed to load products')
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
      setError('You do not have permission to manage products')
      return
    }

    const url = editingProduct 
      ? `/api/admin/products/${editingProduct.id}`
      : '/api/admin/products'
    
    const method = editingProduct ? 'PUT' : 'POST'

    try {
      const response = await fetch(url, {
        method,
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({
          name: formData.name,
          unit: formData.unit,
          iconUrl: formData.iconUrl || null,
          categoryId: null
        })
      })

      if (response.ok) {
        setShowForm(false)
        setEditingProduct(null)
        setFormData({ name: '', unit: '', iconUrl: '' })
        fetchProducts()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to save product')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleInlineEdit = (product: Product) => {
    setInlineEditingId(product.id)
    setInlineFormData({
      name: product.name,
      unit: product.unit,
      iconUrl: product.iconUrl || ''
    })
  }

  const handleInlineSave = async (productId: string) => {
    if (!hasPermission(2)) {
      setError('You do not have permission to manage products')
      return
    }

    try {
      const response = await fetch(`/api/admin/products/${productId}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({
          name: inlineFormData.name,
          unit: inlineFormData.unit,
          iconUrl: inlineFormData.iconUrl || null,
          categoryId: null
        })
      })

      if (response.ok) {
        setInlineEditingId(null)
        fetchProducts()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to update product')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleInlineCancel = () => {
    setInlineEditingId(null)
    setInlineFormData({ name: '', unit: '', iconUrl: '' })
  }

  const handleEdit = (product: Product) => {
    setEditingProduct(product)
    setFormData({
      name: product.name,
      unit: product.unit,
      iconUrl: product.iconUrl || ''
    })
    setShowForm(true)
  }

  const handleDelete = async (productId: string) => {
    if (!hasPermission(2)) {
      setError('You do not have permission to delete products')
      return
    }

    if (!confirm('Are you sure you want to delete this product?')) return

    try {
      const response = await fetch(`/api/admin/products/${productId}`, {
        method: 'DELETE',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchProducts()
      } else {
        const ct = response.headers.get('content-type') || ''
        if (ct.includes('application/json')) {
          const data = await response.json().catch(() => null) as ({ error?: string; details?: string } | null)
          setError(data?.details || data?.error || `Failed to delete product (HTTP ${response.status})`)
        } else {
          const txt = await response.text().catch(() => '')
          setError(txt || `Failed to delete product (HTTP ${response.status})`)
        }
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleCancel = () => {
    setShowForm(false)
    setEditingProduct(null)
    setFormData({ name: '', unit: '', iconUrl: '' })
  }

  const handleSearchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setSearch(e.target.value)
    setCurrentPage(1)
  }

  if (loading) {
    return <div className="admin-loading">Loading products...</div>
  }

  return (
    <div className="admin-products">
      <div className="admin-products-header">
        <h1>Products Management</h1>
        {hasPermission(2) && (
          <button 
            className="btn-add"
            onClick={() => setShowForm(true)}
          >
            Add New Product
          </button>
        )}
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="search-form">
        <input
          type="text"
          placeholder="Search products..."
          value={search}
          onChange={handleSearchChange}
          className="search-input"
        />
        <button type="button" onClick={() => fetchProducts()} className="btn-search">Search</button>
      </div>

      {showForm && hasPermission(2) && (
        <div className="admin-product-form">
          <h3>{editingProduct ? 'Edit Product' : 'Add New Product'}</h3>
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
                <label>Unit *</label>
                <input
                  type="text"
                  value={formData.unit}
                  onChange={(e) => setFormData({...formData, unit: e.target.value})}
                  placeholder="шт., г., мл., ст.л."
                  required
                />
              </div>
              
              <div className="form-group">
                <label>Icon</label>
                <input
                  type="text"
                  value={formData.iconUrl}
                  onChange={(e) => setFormData({...formData, iconUrl: e.target.value})}
                  placeholder="🥘"
                />
              </div>
            </div>
            
            <div className="form-actions">
              <button type="submit" className="btn-save">
                {editingProduct ? 'Update' : 'Create'}
              </button>
              <button type="button" className="btn-cancel" onClick={handleCancel}>
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      <div className="admin-products-list">
        {products.length === 0 ? (
          <div className="admin-empty-state">
            <p>No products found</p>
          </div>
        ) : (
          <div className="products-table">
            <table>
              <thead>
                <tr>
                  <th>Icon</th>
                  <th>Name</th>
                  <th>Unit</th>
                  <th>Recipes</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {products.map(product => (
                  <tr key={product.id}>
                    <td className="product-icon">
                      {product.iconUrl?.startsWith('http') || product.iconUrl?.startsWith('/') ? (
                        <img src={product.iconUrl} alt={product.name} style={{ width: 20, height: 20, objectFit: 'contain' }} />
                      ) : (
                        product.iconUrl || '🥘'
                      )}
                    </td>
                    <td className="product-name">
                      {inlineEditingId === product.id ? (
                        <input
                          type="text"
                          value={inlineFormData.name}
                          onChange={(e) => setInlineFormData({...inlineFormData, name: e.target.value})}
                          className="inline-input"
                          autoFocus
                        />
                      ) : (
                        product.name
                      )}
                    </td>
                    <td className="product-unit">
                      {inlineEditingId === product.id ? (
                        <input
                          type="text"
                          value={inlineFormData.unit}
                          onChange={(e) => setInlineFormData({...inlineFormData, unit: e.target.value})}
                          className="inline-input"
                          style={{ width: '80px' }}
                        />
                      ) : (
                        product.unit
                      )}
                    </td>
                    <td className="product-recipes">
                      {product.recipesCount || 0}
                    </td>
                    <td className="product-actions">
                      {hasPermission(2) && (
                        <>
                          {inlineEditingId === product.id ? (
                            <>
                              <button 
                                onClick={() => handleInlineSave(product.id)}
                                className="btn-save"
                                style={{ padding: '4px 8px', fontSize: '12px' }}
                              >
                                Save
                              </button>
                              <button 
                                onClick={handleInlineCancel}
                                className="btn-cancel"
                                style={{ padding: '4px 8px', fontSize: '12px' }}
                              >
                                Cancel
                              </button>
                            </>
                          ) : (
                            <>
                              <button 
                                onClick={() => handleInlineEdit(product)}
                                className="btn-edit"
                              >
                                Edit
                              </button>
                              <button 
                                onClick={() => handleDelete(product.id)}
                                className="btn-delete"
                                disabled={(product.recipesCount || 0) > 0}
                              >
                                Delete
                              </button>
                            </>
                          )}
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
