import { useEffect, useState } from 'react'
import { useParams, Link } from 'react-router-dom'
import { useAdminAuth } from '../hooks/useAdminAuth'

type RecipeDetails = {
  id: string
  title: string
  description: string
  descriptionType: string
  textDescription?: string | null
  cookingTimeMinutes: number
  caloriesPerServing?: number | null
  servingsCount: number
  status: number
  rejectionComment?: string | null
  createdAt: string
  publishedAt?: string | null
  author: { id: string; userName: string; displayName?: string | null; avatarUrl?: string | null }
  category: { id: string; name: string }
  imageUrls: string[]
  ingredients: {
    productId?: string | null
    productName?: string | null
    productUnit?: string | null
    productIconUrl?: string | null
    proposedName?: string | null
    proposedUnit?: string | null
    amount: string
    orderIndex: number
  }[]
  steps: { id: string; orderIndex: number; description: string; imageUrl?: string | null }[]
}

export function AdminRecipeDetailsPage() {
  const { id } = useParams<{ id: string }>()
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const [recipe, setRecipe] = useState<RecipeDetails | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const load = async () => {
    if (!id) return
    setLoading(true)
    setError('')
    try {
      const r = await fetch(`/api/admin/recipes/${id}`, { headers: getAuthHeaders() })
      if (!r.ok) {
        const data = await r.json().catch(() => ({})) as { error?: string }
        throw new Error(data.error || 'Failed to load recipe')
      }
      const data = await r.json()
      setRecipe(data)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Network error')
      setRecipe(null)
    } finally {
      setLoading(false)
    }
  }

  const del = async () => {
    if (!id) return
    if (!hasPermission(2)) {
      setError('You do not have permission to delete recipes')
      return
    }

    const ok = window.confirm('Удалить рецепт? Действие необратимо.')
    if (!ok) return

    try {
      const r = await fetch(`/api/admin/recipes/${id}`, { method: 'DELETE', headers: getAuthHeaders() })
      if (!r.ok) {
        const data = await r.json().catch(() => ({})) as { error?: string; details?: string }
        throw new Error(data.details || data.error || 'Failed to delete recipe')
      }
      window.location.href = '/hide/admin/recipes'
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Network error')
    }
  }

  const banUser = async () => {
    if (!id) return
    if (!hasPermission(4)) {
      setError('You do not have permission to ban users')
      return
    }

    const ok = window.confirm('Заблокировать пользователя и удалить все его рецепты на модерации?')
    if (!ok) return

    const reason = prompt('Причина блокировки (можно оставить пустым):') || ''

    try {
      const r = await fetch(`/api/admin/recipes/${id}/ban-user`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
        body: JSON.stringify({ reason })
      })
      if (!r.ok) {
        const data = await r.json().catch(() => ({})) as { error?: string; details?: string }
        throw new Error(data.details || data.error || 'Failed to ban user')
      }
      window.location.href = '/hide/admin/recipes'
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Network error')
    }
  }

  useEffect(() => {
    load()
  }, [id])

  const approve = async () => {
    if (!id) return
    if (!hasPermission(1)) {
      setError('You do not have permission to approve recipes')
      return
    }
    try {
      const r = await fetch(`/api/admin/recipes/${id}/approve`, { method: 'POST', headers: getAuthHeaders() })
      if (!r.ok) {
        const data = await r.json().catch(() => ({})) as { error?: string }
        throw new Error(data.error || 'Failed to approve recipe')
      }
      await load()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Network error')
    }
  }

  const reject = async () => {
    if (!id) return
    if (!hasPermission(1)) {
      setError('You do not have permission to reject recipes')
      return
    }
    const reason = prompt('Please provide a reason for rejection:')
    if (!reason) return
    try {
      const r = await fetch(`/api/admin/recipes/${id}/reject`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', ...getAuthHeaders() },
        body: JSON.stringify({ reason })
      })
      if (!r.ok) {
        const data = await r.json().catch(() => ({})) as { error?: string }
        throw new Error(data.error || 'Failed to reject recipe')
      }
      await load()
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Network error')
    }
  }

  if (loading) return <div className="admin-loading">Loading recipe...</div>
  if (error) return <div className="admin-error">{error}</div>
  if (!recipe) return <div className="admin-error">No data available</div>

  const statusLabel = recipe.status === 1 ? 'Published' : recipe.status === 2 ? 'Rejected' : 'Pending'

  return (
    <div style={{ maxWidth: 1100, margin: '0 auto', padding: 24 }}>
      <div style={{ marginBottom: 16 }}>
        <Link to="/hide/admin/recipes" style={{ color: 'var(--text-muted)', textDecoration: 'none' }}>← Back to recipes</Link>
      </div>

      <div style={{ display: 'flex', gap: 24, alignItems: 'flex-start', marginBottom: 24 }}>
        <div style={{ flex: 1 }}>
          <h1 style={{ marginTop: 0, marginBottom: 8 }}>{recipe.title}</h1>
          <div style={{ color: 'var(--text-muted)', marginBottom: 12 }}>
            Status: <b>{statusLabel}</b>
            {recipe.status === 2 && recipe.rejectionComment && (
              <span style={{ color: '#ef4444' }}> · Причина: {recipe.rejectionComment}</span>
            )}
          </div>
          <div style={{ color: 'var(--text-muted)', marginBottom: 12 }}>
            Author: <b>@{recipe.author.userName}</b> · Category: <b>{recipe.category.name}</b>
          </div>
          <div style={{ color: 'var(--text-muted)', marginBottom: 12 }}>
            Cooking time: <b>{recipe.cookingTimeMinutes} min</b> · Servings: <b>{recipe.servingsCount}</b>
            {recipe.caloriesPerServing != null && (
              <span> · Calories: <b>{recipe.caloriesPerServing}</b></span>
            )}
          </div>

          <p style={{ whiteSpace: 'pre-wrap' }}>{recipe.description}</p>

          {recipe.textDescription && (
            <div style={{ marginTop: 16 }}>
              <h3 style={{ marginBottom: 8 }}>Full description</h3>
              <p style={{ whiteSpace: 'pre-wrap' }}>{recipe.textDescription}</p>
            </div>
          )}

          {recipe.steps.length > 0 && (
            <div style={{ marginTop: 16 }}>
              <h3 style={{ marginBottom: 8 }}>Steps</h3>
              <ol style={{ paddingLeft: 20 }}>
                {recipe.steps.map(s => (
                  <li key={s.id} style={{ marginBottom: 12 }}>
                    <div style={{ whiteSpace: 'pre-wrap' }}>{s.description}</div>
                    {s.imageUrl && (
                      <div style={{ marginTop: 8 }}>
                        <img src={s.imageUrl} alt="step" style={{ width: '100%', maxWidth: 520, borderRadius: 12, border: '1px solid var(--border)' }} />
                      </div>
                    )}
                  </li>
                ))}
              </ol>
            </div>
          )}
        </div>

        <div style={{ width: 360 }}>
          <div style={{ border: '1px solid var(--border)', borderRadius: 12, padding: 16, marginBottom: 16 }}>
            <h3 style={{ marginTop: 0, marginBottom: 12 }}>Images</h3>
            {recipe.imageUrls.length === 0 ? (
              <div style={{ color: 'var(--text-muted)' }}>No images</div>
            ) : (
              <div style={{ display: 'grid', gridTemplateColumns: 'repeat(2, 1fr)', gap: 8 }}>
                {recipe.imageUrls.map((u, idx) => (
                  <a key={idx} href={u} target="_blank" rel="noreferrer">
                    <img src={u} alt="recipe" style={{ width: '100%', height: 110, objectFit: 'cover', borderRadius: 10, border: '1px solid var(--border)' }} />
                  </a>
                ))}
              </div>
            )}
          </div>

          <div style={{ border: '1px solid var(--border)', borderRadius: 12, padding: 16, marginBottom: 16 }}>
            <h3 style={{ marginTop: 0, marginBottom: 12 }}>Ingredients</h3>
            {recipe.ingredients.length === 0 ? (
              <div style={{ color: 'var(--text-muted)' }}>No ingredients</div>
            ) : (
              <ul style={{ listStyle: 'none', padding: 0, margin: 0 }}>
                {recipe.ingredients.map((i) => (
                  <li key={(i.productId || i.proposedName || 'ing') + ':' + i.orderIndex} style={{ display: 'flex', gap: 10, alignItems: 'center', marginBottom: 10 }}>
                    {i.productIconUrl ? (
                      <img src={i.productIconUrl} alt="" width={24} height={24} style={{ borderRadius: 6 }} />
                    ) : (
                      <div style={{ width: 24, height: 24, borderRadius: 6, background: 'var(--bg-soft)', border: '1px solid var(--border)' }} />
                    )}
                    <div style={{ flex: 1 }}>
                      <div style={{ fontWeight: 600 }}>
                        {i.productName || i.proposedName || '—'}
                        {i.productId == null && i.proposedName && (
                          <span style={{ marginLeft: 8, fontSize: 12, color: '#f59e0b' }}>(предложено)</span>
                        )}
                      </div>
                      <div style={{ color: 'var(--text-muted)', fontSize: 12 }}>{i.productUnit || i.proposedUnit || ''}</div>
                    </div>
                    <div style={{ minWidth: 120, textAlign: 'right' }}>{i.amount}</div>
                  </li>
                ))}
              </ul>
            )}
          </div>

          {recipe.status === 0 && hasPermission(1) && (
            <div style={{ display: 'flex', gap: 12 }}>
              <button className="btn-approve" onClick={approve} style={{ flex: 1 }}>Approve</button>
              <button className="btn-reject" onClick={reject} style={{ flex: 1 }}>Reject</button>
            </div>
          )}

          {recipe.status === 0 && hasPermission(4) && (
            <div style={{ marginTop: 12 }}>
              <button className="btn-reject" onClick={banUser} style={{ width: '100%' }}>Ban user</button>
            </div>
          )}

          {hasPermission(2) && (
            <div style={{ marginTop: 12 }}>
              <button className="btn-reject" onClick={del} style={{ width: '100%' }}>Delete recipe</button>
            </div>
          )}
        </div>
      </div>
    </div>
  )
}
