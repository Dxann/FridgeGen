import { useState, useEffect } from 'react'
import { useSearchParams, Link } from 'react-router-dom'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminRecipesPage.css'

interface Recipe {
  id: string
  title: string
  description: string
  authorId: string
  authorName: string
  status: number
  rejectionComment?: string | null
  createdAt: string
  updatedAt: string
  imageUrl?: string
  categoriesCount: number
  likesCount: number
}

interface RecipesResponse {
  recipes: Recipe[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
}

export function AdminRecipesPage() {
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [searchParams, setSearchParams] = useSearchParams()
  const [recipes, setRecipes] = useState<Recipe[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [totalCount, setTotalCount] = useState(0)
  const [totalPages, setTotalPages] = useState(0)
  const [currentPage, setCurrentPage] = useState(1)
  const [searchInput, setSearchInput] = useState('')

  const status = searchParams.get('status') || 'all'
  const page = parseInt(searchParams.get('page') || '1')
  const search = searchParams.get('search') || ''

  const getStatusLabel = (s: number) => (s === 1 ? 'Published' : s === 2 ? 'Rejected' : 'Pending')
  const getStatusClass = (s: number) => (s === 1 ? 'published' : s === 2 ? 'rejected' : 'pending')

  useEffect(() => {
    fetchRecipes()
  }, [status, page, search])

  useEffect(() => {
    setSearchInput(search)
  }, [search])

  const fetchRecipes = async () => {
    setLoading(true)
    try {
      const params = new URLSearchParams({
        status,
        page: page.toString(),
        pageSize: '5'
      })

      if (search) {
        params.set('search', search)
      }

      const response = await fetch(`/api/admin/recipes?${params}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data: RecipesResponse = await response.json()
        setRecipes(data.recipes)
        setTotalCount(data.totalCount)
        setTotalPages(data.totalPages)
        setCurrentPage(data.page)
      } else {
        setError('Failed to load recipes')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  const handleDelete = async (recipeId: string) => {
    if (!hasPermission(2)) {
      setError('You do not have permission to delete recipes')
      return
    }

    const ok = window.confirm('Удалить рецепт? Действие необратимо.')
    if (!ok) return

    try {
      const response = await fetch(`/api/admin/recipes/${recipeId}`, {
        method: 'DELETE',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchRecipes()
      } else {
        const data = await response.json().catch(() => null) as ({ error?: string; details?: string } | null)
        setError(data?.details || data?.error || `Failed to delete recipe (HTTP ${response.status})`)
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleApprove = async (recipeId: string) => {
    if (!hasPermission(1)) {
      setError('You do not have permission to approve recipes')
      return
    }

    try {
      const response = await fetch(`/api/admin/recipes/${recipeId}/approve`, {
        method: 'POST',
        headers: getAuthHeaders()
      })

      if (response.ok) {
        fetchRecipes()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to approve recipe')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleReject = async (recipeId: string) => {
    if (!hasPermission(1)) {
      setError('You do not have permission to reject recipes')
      return
    }

    const reason = prompt('Please provide a reason for rejection:')
    if (!reason) return

    try {
      const response = await fetch(`/api/admin/recipes/${recipeId}/reject`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({ reason })
      })

      if (response.ok) {
        fetchRecipes()
      } else {
        const data = await response.json()
        setError(data.error || 'Failed to reject recipe')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handleStatusChange = (newStatus: string) => {
    const params = new URLSearchParams(searchParams)
    params.set('status', newStatus)
    params.delete('page')
    setSearchParams(params)
  }

  const handleSearchSubmit = (e: React.FormEvent) => {
    e.preventDefault()
    const params = new URLSearchParams(searchParams)
    const v = searchInput.trim()
    if (v) params.set('search', v)
    else params.delete('search')
    params.delete('page')
    setSearchParams(params)
  }

  const handleBanUser = async (recipeId: string) => {
    if (!hasPermission(4)) {
      setError('You do not have permission to ban users')
      return
    }

    const ok = window.confirm('Заблокировать пользователя и удалить все его рецепты на модерации?')
    if (!ok) return

    const reason = prompt('Причина блокировки (можно оставить пустым):') || ''

    try {
      const response = await fetch(`/api/admin/recipes/${recipeId}/ban-user`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify({ reason })
      })

      if (response.ok) {
        fetchRecipes()
      } else {
        const data = await response.json().catch(() => ({})) as { error?: string }
        setError(data.error || 'Failed to ban user')
      }
    } catch (err) {
      setError('Network error')
    }
  }

  const handlePageChange = (newPage: number) => {
    const params = new URLSearchParams(searchParams)
    params.set('page', newPage.toString())
    setSearchParams(params)
  }

  if (loading) {
    return <div className="admin-loading">Loading recipes...</div>
  }

  return (
    <div className="admin-recipes">
      <div className="admin-recipes-header">
        <h1>Recipes Management</h1>
        <div className="admin-recipes-filters">
          <div className="filter-tabs">
            <button
              className={`filter-tab ${status === 'all' ? 'active' : ''}`}
              onClick={() => handleStatusChange('all')}
            >
              All ({totalCount})
            </button>
            <button
              className={`filter-tab ${status === 'pending' ? 'active' : ''}`}
              onClick={() => handleStatusChange('pending')}
            >
              Pending
            </button>
            <button
              className={`filter-tab ${status === 'published' ? 'active' : ''}`}
              onClick={() => handleStatusChange('published')}
            >
              Published
            </button>
            <button
              className={`filter-tab ${status === 'rejected' ? 'active' : ''}`}
              onClick={() => handleStatusChange('rejected')}
            >
              Rejected
            </button>
          </div>

          <form onSubmit={handleSearchSubmit} style={{ marginTop: 12, display: 'flex', gap: 10, alignItems: 'center', flexWrap: 'wrap' }}>
            <input
              value={searchInput}
              onChange={(e) => setSearchInput(e.target.value)}
              placeholder="Поиск по названию или @username"
              style={{
                flex: '1 1 320px',
                minWidth: 240,
                padding: '10px 12px',
                borderRadius: 8,
                border: '2px solid #e1e5e9'
              }}
            />
            <button type="submit" className="pagination-btn">Search</button>
            {search && (
              <button
                type="button"
                className="pagination-btn"
                onClick={() => {
                  const params = new URLSearchParams(searchParams)
                  params.delete('search')
                  params.delete('page')
                  setSearchParams(params)
                }}
              >
                Clear
              </button>
            )}
          </form>
        </div>
      </div>

      {error && <div className="admin-error">{error}</div>}

      <div className="admin-recipes-list">
        {recipes.length === 0 ? (
          <div className="admin-empty-state">
            <p>No recipes found</p>
          </div>
        ) : (
          recipes.map(recipe => (
            <div key={recipe.id} className="admin-recipe-card">
              <div className="admin-recipe-image">
                {recipe.imageUrl ? (
                  <img src={recipe.imageUrl} alt={recipe.title} />
                ) : (
                  <div className="admin-recipe-no-image">🍽️</div>
                )}
              </div>
              
              <div className="admin-recipe-content">
                <div className="admin-recipe-header">
                  <h3>
                    <Link to={`/hide/admin/recipes/${recipe.id}`}>
                      {recipe.title}
                    </Link>
                  </h3>
                  <div className="admin-recipe-status">
                    <span className={`status-badge ${getStatusClass(recipe.status)}`}>
                      {getStatusLabel(recipe.status)}
                    </span>
                  </div>
                </div>

                <p className="admin-recipe-description">{recipe.description}</p>

                <div className="admin-recipe-meta">
                  <span>By {recipe.authorName}</span>
                  <span>•</span>
                  <span>{new Date(recipe.createdAt).toLocaleDateString()}</span>
                  <span>•</span>
                  <span>{recipe.categoriesCount} categories</span>
                  <span>•</span>
                  <span>{recipe.likesCount} likes</span>
                </div>

                {recipe.status === 2 && recipe.rejectionComment && (
                  <div style={{ marginTop: 8, color: '#ef4444' }}>
                    Причина отказа: {recipe.rejectionComment}
                  </div>
                )}

                {recipe.status === 0 && hasPermission(1) && (
                  <div className="admin-recipe-actions">
                    <button
                      onClick={() => handleApprove(recipe.id)}
                      className="btn-approve"
                    >
                      Approve
                    </button>
                    <button
                      onClick={() => handleReject(recipe.id)}
                      className="btn-reject"
                    >
                      Reject
                    </button>
                    {hasPermission(4) && (
                      <button
                        onClick={() => handleBanUser(recipe.id)}
                        className="btn-reject"
                      >
                        Ban user
                      </button>
                    )}
                  </div>
                )}

                {hasPermission(2) && (
                  <div className="admin-recipe-actions" style={{ marginTop: 10 }}>
                    <button
                      onClick={() => window.location.href = `/hide/admin/recipes/${recipe.id}/edit`}
                      className="btn-edit"
                      style={{ marginRight: 8 }}
                    >
                      Edit
                    </button>
                    <button
                      onClick={() => handleDelete(recipe.id)}
                      className="btn-reject"
                    >
                      Delete
                    </button>
                  </div>
                )}
              </div>
            </div>
          ))
        )}
      </div>

      {totalPages > 1 && (
        <div className="admin-pagination">
          <button
            onClick={() => handlePageChange(currentPage - 1)}
            disabled={currentPage === 1}
            className="pagination-btn"
          >
            Previous
          </button>
          
          <span className="pagination-info">
            Page {currentPage} of {totalPages}
          </span>
          
          <button
            onClick={() => handlePageChange(currentPage + 1)}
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
