import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { useAdminAuth } from '../hooks/useAdminAuth'
import './AdminRecipeEditPage.css'

interface Recipe {
  id: string
  title: string
  description: string
  descriptionType: number
  textDescription?: string
  cookingTimeMinutes?: number
  caloriesPerServing?: number
  servingsCount?: number
  status: number
  categoryId: string
  imageUrls: string[]
  ingredients: Array<{
    productId: string
    productName: string
    productUnit: string
    productIconUrl?: string
    amount: number
    orderIndex: number
  }>
  steps: Array<{
    id: string
    orderIndex: number
    description: string
    imageUrl?: string
  }>
}

interface Category {
  id: string
  name: string
}

interface Product {
  id: string
  name: string
  unit: string
  iconUrl?: string
}

export function AdminRecipeEditPage() {
  const { id } = useParams<{ id: string }>()
  const { getAuthHeaders, hasPermission } = useAdminAuth()
  const navigate = useNavigate()
  
  const [recipe, setRecipe] = useState<Recipe | null>(null)
  const [categories, setCategories] = useState<Category[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const [productSearch, setProductSearch] = useState('')
  const [showProductDropdown, setShowProductDropdown] = useState<number | null>(null)
  const [loading, setLoading] = useState(true)
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  const [formData, setFormData] = useState({
    title: '',
    description: '',
    descriptionType: 0,
    textDescription: '',
    cookingTimeMinutes: '',
    caloriesPerServing: '',
    servingsCount: '',
    categoryId: ''
  })

  const [ingredients, setIngredients] = useState<Array<{
    id: string
    productId: string
    productName: string
    productUnit: string
    productIconUrl?: string
    amount: ''
    orderIndex: number
  }>>([])

  const [steps, setSteps] = useState<Array<{
    id: string
    orderIndex: number
    description: ''
    imageUrl?: string
  }>>([])

  useEffect(() => {
    if (!id) return
    fetchRecipe()
    fetchCategories()
    fetchProducts()
  }, [id])

  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (showProductDropdown !== null) {
        const target = event.target as HTMLElement
        if (!target.closest('.product-search-container')) {
          setShowProductDropdown(null)
          setProductSearch('')
        }
      }
    }

    document.addEventListener('mousedown', handleClickOutside)
    return () => document.removeEventListener('mousedown', handleClickOutside)
  }, [showProductDropdown])

  const fetchRecipe = async () => {
    try {
      const response = await fetch(`/api/admin/recipes/${id}`, {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setRecipe(data)
        setFormData({
          title: data.title,
          description: data.description,
          descriptionType: data.descriptionType === 'step' ? 0 : 1,
          textDescription: data.textDescription || '',
          cookingTimeMinutes: data.cookingTimeMinutes?.toString() || '',
          caloriesPerServing: data.caloriesPerServing?.toString() || '',
          servingsCount: data.servingsCount?.toString() || '',
          categoryId: data.category?.id || ''
        })
        setIngredients(data.ingredients.map((i: any) => ({
          ...i,
          amount: i.amount.toString()
        })))
        setSteps(data.steps)
      } else {
        setError('Failed to load recipe')
      }
    } catch (err) {
      setError('Network error')
    } finally {
      setLoading(false)
    }
  }

  const fetchCategories = async () => {
    try {
      const response = await fetch('/api/categories', {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setCategories(data)
      }
    } catch (err) {
      console.error('Failed to load categories:', err)
    }
  }

  const fetchProducts = async () => {
    try {
      const response = await fetch('/api/products', {
        headers: getAuthHeaders()
      })

      if (response.ok) {
        const data = await response.json()
        setProducts(data)
      }
    } catch (err) {
      console.error('Failed to load products:', err)
    }
  }

  const filteredProducts = products.filter(product => 
    product.name.toLowerCase().includes(productSearch.toLowerCase())
  )

  const handleProductSelect = (index: number, productId: string) => {
    updateIngredient(index, 'productId', productId)
    setShowProductDropdown(null)
    setProductSearch('')
  }

  const handleSave = async () => {
    if (!hasPermission(2)) {
      setError('You do not have permission to edit recipes')
      return
    }

    // Validation
    if (!formData.title.trim()) {
      setError('Title is required')
      return
    }
    if (!formData.description.trim()) {
      setError('Description is required')
      return
    }
    if (!formData.categoryId) {
      setError('Category is required')
      return
    }

    const validIngredients = ingredients.filter(i => i.productId && i.amount)
    if (validIngredients.length === 0) {
      setError('At least one ingredient is required')
      return
    }

    setSaving(true)
    setError('')
    setSuccess('')

    try {
      const requestData = {
        title: formData.title,
        description: formData.description,
        descriptionType: formData.descriptionType,
        textDescription: formData.textDescription,
        cookingTimeMinutes: formData.cookingTimeMinutes ? parseInt(formData.cookingTimeMinutes) : null,
        caloriesPerServing: formData.caloriesPerServing ? parseInt(formData.caloriesPerServing) : null,
        servingsCount: formData.servingsCount ? parseInt(formData.servingsCount) : null,
        categoryId: formData.categoryId,
        ingredients: validIngredients.map(i => ({
              id: i.id,
              productId: i.productId,
              amount: parseFloat(i.amount),
              orderIndex: i.orderIndex
            }))
      }

      console.log('Sending data:', requestData)

      const response = await fetch(`/api/admin/recipes/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          ...getAuthHeaders()
        },
        body: JSON.stringify(requestData)
      })

      if (response.ok) {
        setSuccess('Recipe updated successfully!')
        setTimeout(() => navigate('/hide/admin/recipes'), 2000)
      } else {
        const data = await response.json()
        console.error('Server error:', data)
        setError(data.error || 'Failed to update recipe')
      }
    } catch (err) {
      console.error('Network error:', err)
      setError('Network error')
    } finally {
      setSaving(false)
    }
  }

  const addIngredient = () => {
    setIngredients([...ingredients, {
      id: `new-${ingredients.length}`,
      productId: '',
      productName: '',
      productUnit: '',
      amount: '',
      orderIndex: ingredients.length
    }])
  }

  const removeIngredient = (index: number) => {
    setIngredients(ingredients.filter((_, i) => i !== index))
  }

  const updateIngredient = (index: number, field: string, value: string) => {
    const updated = [...ingredients]
    updated[index] = { ...updated[index], [field]: value }
    
    // If product changed, update product info
    if (field === 'productId') {
      const selectedProduct = products.find(p => p.id === value)
      if (selectedProduct) {
        updated[index] = {
          ...updated[index],
          productId: selectedProduct.id,
          productName: selectedProduct.name,
          productUnit: selectedProduct.unit,
          productIconUrl: selectedProduct.iconUrl
        }
      }
    } else {
      updated[index] = { ...updated[index], [field]: value }
    }
    
    setIngredients(updated)
  }

  const addStep = () => {
    setSteps([...steps, {
      id: '',
      orderIndex: steps.length,
      description: '',
      imageUrl: ''
    }])
  }

  const removeStep = (index: number) => {
    setSteps(steps.filter((_, i) => i !== index))
  }

  const updateStep = (index: number, field: string, value: string) => {
    const updated = [...steps]
    updated[index] = { ...updated[index], [field]: value }
    setSteps(updated)
  }

  if (loading) {
    return <div className="admin-loading">Loading recipe...</div>
  }

  if (!recipe) {
    return <div className="admin-error">Recipe not found</div>
  }

  return (
    <div className="admin-recipe-edit">
      <div className="admin-recipe-edit-header">
        <h1>Edit Recipe</h1>
        <div className="header-actions">
          <button onClick={() => navigate('/hide/admin/recipes')} className="btn-cancel">
            Back to Recipes
          </button>
          <button onClick={handleSave} disabled={saving} className="btn-save">
            {saving ? 'Saving...' : 'Save Changes'}
          </button>
        </div>
      </div>

      {error && <div className="admin-error">{error}</div>}
      {success && <div className="admin-success">{success}</div>}

      <div className="admin-recipe-edit-form">
        <div className="form-section">
          <h3>Basic Information</h3>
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
              <label>Category *</label>
              <select
                value={formData.categoryId}
                onChange={(e) => setFormData({...formData, categoryId: e.target.value})}
                required
              >
                <option value="">Select category</option>
                {categories.map(cat => (
                  <option key={cat.id} value={cat.id}>{cat.name}</option>
                ))}
              </select>
            </div>

            <div className="form-group full-width">
              <label>Short Description *</label>
              <textarea
                value={formData.description}
                onChange={(e) => setFormData({...formData, description: e.target.value})}
                maxLength={250}
                rows={3}
                required
              />
              <div className="char-count">{formData.description.length}/250</div>
            </div>

            <div className="form-group">
              <label>Cooking Time (minutes)</label>
              <input
                type="number"
                value={formData.cookingTimeMinutes}
                onChange={(e) => setFormData({...formData, cookingTimeMinutes: e.target.value})}
                min="1"
              />
            </div>

            <div className="form-group">
              <label>Calories per Serving</label>
              <input
                type="number"
                value={formData.caloriesPerServing}
                onChange={(e) => setFormData({...formData, caloriesPerServing: e.target.value})}
                min="1"
              />
            </div>

            <div className="form-group">
              <label>Servings Count</label>
              <input
                type="number"
                value={formData.servingsCount}
                onChange={(e) => setFormData({...formData, servingsCount: e.target.value})}
                min="1"
              />
            </div>
          </div>
        </div>

        <div className="form-section">
          <h3>Ingredients</h3>
          <div className="ingredients-list">
            {ingredients.map((ingredient, index) => (
              <div key={index} className="ingredient-row">
                <div className="product-search-container">
                  <input
                    type="text"
                    placeholder="Search product..."
                    value={showProductDropdown === index ? productSearch : (ingredient.productName || '')}
                    onChange={(e) => {
                      setProductSearch(e.target.value)
                      setShowProductDropdown(index)
                    }}
                    onFocus={() => setShowProductDropdown(index)}
                    className="product-search-input"
                  />
                  {showProductDropdown === index && (
                    <div className="product-dropdown">
                      {filteredProducts.length === 0 ? (
                        <div className="no-results">No products found</div>
                      ) : (
                        filteredProducts.map(product => (
                          <div
                            key={product.id}
                            className="product-option"
                            onClick={() => handleProductSelect(index, product.id)}
                          >
                            <span className="product-option-icon">{product.iconUrl || '🥘'}</span>
                            <span className="product-option-name">{product.name}</span>
                            <span className="product-option-unit">({product.unit})</span>
                          </div>
                        ))
                      )}
                    </div>
                  )}
                </div>
                <input
                  type="number"
                  placeholder="Amount"
                  value={ingredient.amount}
                  onChange={(e) => updateIngredient(index, 'amount', e.target.value)}
                  step="0.1"
                  className="amount-input"
                />
                <div className="product-info">
                  {ingredient.productName && (
                    <span className="product-display">
                      {ingredient.productIconUrl && <span className="product-icon">{ingredient.productIconUrl}</span>}
                      {ingredient.productName} ({ingredient.productUnit})
                    </span>
                  )}
                </div>
                <button
                  type="button"
                  onClick={() => removeIngredient(index)}
                  className="btn-remove"
                >
                  Remove
                </button>
              </div>
            ))}
            <button type="button" onClick={addIngredient} className="btn-add">
              Add Ingredient
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}
