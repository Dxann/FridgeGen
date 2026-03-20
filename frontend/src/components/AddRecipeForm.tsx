import { useState, useEffect } from 'react'
import { useNavigate } from 'react-router-dom'
import { apiGet, apiPost } from '../api/client'

type Category = { id: string; name: string; iconUrl?: string; isCalorieCalculator: boolean }
type Product = { id: string; name: string; unit: string }

type RecipeStep = {
  id: string
  description: string
  imageUrl?: string
}

type ProposedIngredient = {
  id: string
  name: string
  unit: string
  amount: string
}

export function AddRecipeForm() {
  const navigate = useNavigate()
  const [categories, setCategories] = useState<Category[]>([])
  const [products, setProducts] = useState<Product[]>([])
  const [loading, setLoading] = useState(false)
  
  // Форма
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [selectedCategory, setSelectedCategory] = useState('')
  const [cookingTime, setCookingTime] = useState('')
  const [servingsCount, setServingsCount] = useState('1')
  const [caloriesPerServing, setCaloriesPerServing] = useState('')
  const [selectedIngredients, setSelectedIngredients] = useState<string[]>([])
  const [ingredientAmounts, setIngredientAmounts] = useState<Record<string, string>>({})
  const [ingredientSearch, setIngredientSearch] = useState('')
  const [proposedIngredients, setProposedIngredients] = useState<ProposedIngredient[]>([])
  const [newIngredientUnit, setNewIngredientUnit] = useState('')
  const [descriptionType, setDescriptionType] = useState<'step' | 'text'>('step')
  const [textDescription, setTextDescription] = useState('')
  const [steps, setSteps] = useState<RecipeStep[]>([
    { id: '1', description: '' }
  ])
  const [stepImages, setStepImages] = useState<Record<string, File | null>>({})
  const [stepImagePreviews, setStepImagePreviews] = useState<Record<string, string>>({})
  const [images, setImages] = useState<File[]>([])
  const [imagePreviews, setImagePreviews] = useState<string[]>([])

  const autoGrow = (el: HTMLTextAreaElement) => {
    el.style.height = 'auto'
    el.style.height = el.scrollHeight + 'px'
  }

  useEffect(() => {
    apiGet<Category[]>('/categories').then(setCategories).catch(() => setCategories([]))
    apiGet<Product[]>('/products').then(setProducts).catch(() => setProducts([]))
  }, [])

  const handleImageUpload = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(e.target.files || [])

    const allowed = new Set(['jpg', 'jpeg', 'png', 'webp', 'heic', 'heif'])
    for (const f of files) {
      const ext = (f.name.split('.').pop() || '').toLowerCase()
      if (!allowed.has(ext)) {
        alert('Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif')
        e.currentTarget.value = ''
        return
      }
      if (f.size > 10 * 1024 * 1024) {
        alert('Файл слишком большой. Максимум 10MB')
        e.currentTarget.value = ''
        return
      }
    }

    if (images.length + files.length > 3) {
      alert('Максимум 3 фотографии')
      e.currentTarget.value = ''
      return
    }
    
    const newImages = [...images, ...files].slice(0, 3)
    setImages(newImages)
    
    // Создаем превью
    const newPreviews = newImages.map(file => URL.createObjectURL(file))
    setImagePreviews(prev => {
      prev.forEach(url => URL.revokeObjectURL(url))
      return newPreviews
    })

    e.currentTarget.value = ''
  }

  const removeImage = (index: number) => {
    const newImages = images.filter((_, i) => i !== index)
    const newPreviews = imagePreviews.filter((_, i) => i !== index)
    
    setImages(newImages)
    setImagePreviews(newPreviews)
  }

  const addStep = () => {
    const newStep: RecipeStep = {
      id: Date.now().toString(),
      description: ''
    }
    setSteps([...steps, newStep])
  }

  const removeStep = (id: string) => {
    if (steps.length > 1) {
      setSteps(steps.filter(step => step.id !== id))
      setStepImages(prev => {
        const next = { ...prev }
        delete next[id]
        return next
      })
      setStepImagePreviews(prev => {
        const next = { ...prev }
        const old = next[id]
        if (old) URL.revokeObjectURL(old)
        delete next[id]
        return next
      })
    }
  }

  const updateStep = (id: string, description: string) => {
    setSteps(steps.map(step => 
      step.id === id ? { ...step, description } : step
    ))
  }

  const setStepImage = (stepId: string, file: File | null) => {
    setStepImages(prev => ({ ...prev, [stepId]: file }))
    setStepImagePreviews(prev => {
      const next = { ...prev }
      const old = next[stepId]
      if (old) URL.revokeObjectURL(old)
      if (file) next[stepId] = URL.createObjectURL(file)
      else delete next[stepId]
      return next
    })
  }

  const addProposedIngredient = () => {
    const name = ingredientSearch.trim()
    const unit = newIngredientUnit.trim()
    if (!name) {
      alert('Введите название ингредиента')
      return
    }

    const existingProduct = products.find(p => p.name.trim().toLowerCase() === name.toLowerCase())
    if (existingProduct) {
      if (!selectedIngredients.includes(existingProduct.id)) {
        toggleIngredient(existingProduct.id)
      }
      setIngredientSearch('')
      setNewIngredientUnit('')
      return
    }

    if (!unit) {
      alert('Укажите единицу измерения (например: г, мл, шт)')
      return
    }

    const exists = proposedIngredients.some(p => p.name.toLowerCase() === name.toLowerCase() && p.unit.toLowerCase() === unit.toLowerCase())
    if (exists) {
      alert('Такой предложенный ингредиент уже добавлен')
      return
    }

    setProposedIngredients(prev => [
      ...prev,
      { id: Date.now().toString(), name, unit, amount: '' }
    ])
    setIngredientSearch('')
    setNewIngredientUnit('')
  }

  const updateProposedAmount = (id: string, amount: string) => {
    setProposedIngredients(prev => prev.map(p => (p.id === id ? { ...p, amount } : p)))
  }

  const removeProposedIngredient = (id: string) => {
    setProposedIngredients(prev => prev.filter(p => p.id !== id))
  }

  const toggleIngredient = (productId: string) => {
    setSelectedIngredients(prev => {
      const next = prev.includes(productId)
        ? prev.filter(id => id !== productId)
        : [...prev, productId]

      setIngredientAmounts(a => {
        const copy = { ...a }
        if (!next.includes(productId)) delete copy[productId]
        else if (copy[productId] == null) copy[productId] = ''
        return copy
      })

      return next
    })
  }

  const validateImageFile = (file: File) => {
    const ext = (file.name.split('.').pop() || '').toLowerCase()
    if (!['jpg', 'jpeg', 'png', 'webp', 'heic', 'heif'].includes(ext)) {
      return 'Неверный формат изображения. Разрешены: jpg, jpeg, png, webp, heic, heif'
    }
    if (file.size > 10 * 1024 * 1024) {
      return 'Файл слишком большой. Максимум 10MB'
    }
    return null
  }

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    
    if (!title || !description || !selectedCategory || !cookingTime || (selectedIngredients.length === 0 && proposedIngredients.length === 0)) {
      alert('Заполните все обязательные поля')
      return
    }

    if (!servingsCount || isNaN(Number(servingsCount)) || Number(servingsCount) < 1) {
      alert('Укажите количество порций (минимум 1)')
      return
    }

    if (caloriesPerServing && (isNaN(Number(caloriesPerServing)) || Number(caloriesPerServing) < 1)) {
      alert('Калории на порцию должны быть числом больше 0')
      return
    }

    if (proposedIngredients.some(p => !(p.amount || '').trim())) {
      alert('Укажите количество для всех предложенных ингредиентов')
      return
    }

    if (descriptionType === 'step' && steps.some(step => !step.description.trim())) {
      alert('Заполните все шаги приготовления')
      return
    }

    if (descriptionType === 'text' && !textDescription.trim()) {
      alert('Добавьте текстовое описание приготовления')
      return
    }

    setLoading(true)
    
    try {
      const ingredientsPayload = [
        ...selectedIngredients.map((productId, _) => ({
          productId,
          amount: (ingredientAmounts[productId] || '').trim()
        })),
        ...proposedIngredients.map(p => ({
          proposedName: p.name.trim(),
          proposedUnit: p.unit.trim(),
          amount: (p.amount || '').trim()
        }))
      ].map((x, orderIndex) => ({ ...x, orderIndex }))

      const ingredientsJson = JSON.stringify(ingredientsPayload)

      const stepsPayload = steps.map(s => ({ description: s.description }))

      const requestData = {
        title,
        description,
        categoryId: selectedCategory,
        cookingTimeMinutes: parseInt(cookingTime),
        servingsCount: parseInt(servingsCount),
        caloriesPerServing: caloriesPerServing ? parseInt(caloriesPerServing) : null,
        ingredientIds: selectedIngredients.join(','),
        ingredientsJson,
        descriptionType,
        ...(descriptionType === 'text' 
          ? { textDescription } 
          : { stepsJson: JSON.stringify(stepsPayload) })
      }

      const created = await apiPost<{ recipeId: string }>('/recipes', requestData)

      if (images.length > 0) {
        const token = localStorage.getItem('token')
        const fd = new FormData()
        images.forEach(img => fd.append('Images', img))
        const uploadRes = await fetch(`/api/recipes/${created.recipeId}/images`, {
          method: 'POST',
          headers: token ? { Authorization: `Bearer ${token}` } : undefined,
          body: fd
        })

        if (!uploadRes.ok) {
          const data = await uploadRes.json().catch(() => ({})) as { error?: string }
          throw new Error(data.error || 'Ошибка загрузки изображений')
        }
      }

      if (descriptionType === 'step') {
        const token = localStorage.getItem('token')
        for (let i = 0; i < steps.length; i++) {
          const step = steps[i]
          const file = stepImages[step.id]
          if (!file) continue

          const err = validateImageFile(file)
          if (err) throw new Error(err)

          const fd = new FormData()
          fd.append('Image', file)
          fd.append('image', file)
          const res = await fetch(`/api/recipes/${created.recipeId}/steps/${i}/image`, {
            method: 'POST',
            headers: token ? { Authorization: `Bearer ${token}` } : undefined,
            body: fd
          })
          if (!res.ok) {
            let message = `Ошибка загрузки фото шага (HTTP ${res.status})`
            const ct = res.headers.get('content-type') || ''
            if (ct.includes('application/json')) {
              const data = await res.json().catch(() => ({})) as { error?: string; message?: string }
              message = data.error || data.message || message
            } else {
              const txt = await res.text().catch(() => '')
              if (txt) message = txt
            }
            throw new Error(message)
          }
        }
      }

      alert('Рецепт отправлен на модерацию')
      navigate('/profile')
    } catch (error) {
      alert(error instanceof Error ? error.message : 'Ошибка при добавлении рецепта')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div style={{ 
      maxWidth: '800px', 
      margin: '0 auto', 
      padding: '32px 16px',
      background: 'var(--bg)',
      borderRadius: 'var(--radius)',
      boxShadow: '0 4px 12px var(--shadow)'
    }}>
      <h1 style={{ 
        textAlign: 'center', 
        marginBottom: '32px',
        background: 'linear-gradient(135deg, var(--gradient-start), var(--gradient-end))',
        WebkitBackgroundClip: 'text',
        WebkitTextFillColor: 'transparent',
        fontSize: '2rem',
        fontWeight: '700'
      }}>
        Добавить рецепт
      </h1>

      <form onSubmit={handleSubmit}>
        {/* Название блюда */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Название блюда: *
          </label>
          <input
            type="text"
            value={title}
            onChange={e => setTitle(e.target.value)}
            style={{
              width: '100%',
              padding: '12px 16px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              fontSize: '1rem',
              transition: 'border-color 0.3s ease'
            }}
            placeholder="Введите название блюда"
            required
          />
        </div>

        {/* Краткое описание */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Краткое описание: *
          </label>
          <textarea
            value={description}
            maxLength={250}
            onChange={e => setDescription(e.target.value)}
            onInput={(e) => autoGrow(e.currentTarget)}
            style={{
              width: '100%',
              padding: '12px 16px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              fontSize: '1rem',
              minHeight: '100px',
              resize: 'none',
              transition: 'border-color 0.3s ease'
            }}
            placeholder="Кратко опишите ваше блюдо"
            required
          />
          <div style={{ marginTop: 6, color: 'var(--text-muted)', fontSize: 12, textAlign: 'right' }}>
            {description.length}/250
          </div>
        </div>

        {/* Фото */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Основные фото (до 3 штук):
          </label>
          <div style={{ display: 'flex', gap: '16px', flexWrap: 'wrap' }}>
            {imagePreviews.map((preview, index) => (
              <div key={index} style={{ position: 'relative' }}>
                <div
                  style={{
                    position: 'relative',
                    width: '120px',
                    height: '120px',
                    borderRadius: 'var(--radius)',
                    overflow: 'hidden',
                    cursor: 'pointer'
                  }}
                  onMouseEnter={(e) => {
                    e.currentTarget.style.opacity = '0.7'
                    const overlay = e.currentTarget.querySelector('.delete-overlay') as HTMLElement
                    if (overlay) overlay.style.display = 'flex'
                  }}
                  onMouseLeave={(e) => {
                    e.currentTarget.style.opacity = '1'
                    const overlay = e.currentTarget.querySelector('.delete-overlay') as HTMLElement
                    if (overlay) overlay.style.display = 'none'
                  }}
                  onClick={() => removeImage(index)}
                >
                  <img
                    src={preview}
                    alt={`Превью ${index + 1}`}
                    style={{
                      width: '120px',
                      height: '120px',
                      objectFit: 'cover',
                      borderRadius: 'var(--radius)',
                      border: '2px solid var(--border)'
                    }}
                  />
                  <div 
                    className="delete-overlay"
                    style={{
                      position: 'absolute',
                      top: 0,
                      left: 0,
                      right: 0,
                      bottom: 0,
                      background: 'rgba(0, 0, 0, 0.5)',
                      display: 'none',
                      alignItems: 'center',
                      justifyContent: 'center',
                      borderRadius: 'var(--radius)'
                    }}
                  >
                    <div style={{
                      width: '40px',
                      height: '40px',
                      borderRadius: '50%',
                      background: 'white',
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                      fontSize: '24px',
                      color: '#ff6b6b',
                      fontWeight: 'bold',
                      cursor: 'pointer'
                    }}>
                      ×
                    </div>
                  </div>
                </div>
              </div>
            ))}
            
            {images.length < 3 && (
              <label style={{
                width: '120px',
                height: '120px',
                border: '2px dashed var(--border)',
                borderRadius: 'var(--radius)',
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                cursor: 'pointer',
                transition: 'border-color 0.3s ease'
              }}>
                <input
                  type="file"
                  accept=".jpg,.jpeg,.png,.webp,.heic,.heif,image/jpeg,image/png,image/webp,image/heic,image/heif"
                  multiple
                  onChange={handleImageUpload}
                  style={{ display: 'none' }}
                />
                <span style={{ color: 'var(--text-muted)', fontSize: '14px' }}>
                  + Добавить фото
                </span>
              </label>
            )}
          </div>
        </div>

        {/* Категория */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Категория: *
          </label>
          <div style={{ display: 'flex', flexWrap: 'wrap', gap: '8px' }}>
            {categories.map(category => (
              <button
                key={category.id}
                type="button"
                onClick={() => setSelectedCategory(category.id)}
                className={selectedCategory === category.id ? 'btn-primary' : 'btn-outline'}
                style={{ fontSize: '0.9rem' }}
              >
                {category.isCalorieCalculator ? '🧮 ' : ''}{category.name}
              </button>
            ))}
          </div>
        </div>

        {/* Время приготовления */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Время приготовления (минуты): *
          </label>
          <input
            type="number"
            value={cookingTime}
            onChange={e => setCookingTime(e.target.value)}
            style={{
              width: '100%',
              padding: '12px 16px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              fontSize: '1rem',
              transition: 'border-color 0.3s ease'
            }}
            placeholder="30"
            min="1"
            required
          />
        </div>

        <div style={{ marginBottom: '24px' }}>
          <label style={{
            display: 'block',
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Количество порций: *
          </label>
          <input
            type="number"
            value={servingsCount}
            onChange={e => setServingsCount(e.target.value)}
            style={{
              width: '100%',
              padding: '12px 16px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              fontSize: '1rem',
              transition: 'border-color 0.3s ease'
            }}
            placeholder="1"
            min="1"
            required
          />
        </div>

        <div style={{ marginBottom: '24px' }}>
          <label style={{
            display: 'block',
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Калории на 1 порцию (необязательно):
          </label>
          <input
            type="number"
            value={caloriesPerServing}
            onChange={e => setCaloriesPerServing(e.target.value)}
            style={{
              width: '100%',
              padding: '12px 16px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              fontSize: '1rem',
              transition: 'border-color 0.3s ease'
            }}
            placeholder="Напр. 250"
            min="1"
          />
        </div>

        {/* Ингредиенты */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Ингредиенты: *
          </label>

          <input
            type="text"
            value={ingredientSearch}
            onChange={(e) => setIngredientSearch(e.target.value)}
            placeholder="Поиск ингредиента..."
            style={{
              width: '100%',
              padding: '10px 12px',
              borderRadius: 'var(--radius)',
              border: '2px solid var(--border)',
              marginBottom: 10
            }}
          />

          <div style={{ display: 'flex', gap: 10, alignItems: 'center', marginBottom: 10, flexWrap: 'wrap' }}>
            <input
              type="text"
              value={newIngredientUnit}
              onChange={(e) => setNewIngredientUnit(e.target.value)}
              placeholder="Ед. изм. (г, мл, шт...)"
              style={{
                width: 220,
                padding: '10px 12px',
                borderRadius: 'var(--radius)',
                border: '2px solid var(--border)'
              }}
            />
            <button
              type="button"
              className="btn-outline"
              onClick={addProposedIngredient}
              title="Добавить новый ингредиент, если не найден в списке"
            >
              + Добавить новый ингредиент
            </button>
            <div style={{ color: 'var(--text-muted)', fontSize: 12 }}>
              Если ингредиента нет в списке — предложи его. После модерации он добавится в базу.
            </div>
          </div>

          <div style={{ 
            maxHeight: '200px', 
            overflowY: 'auto',
            border: '2px solid var(--border)',
            borderRadius: 'var(--radius)',
            padding: '12px'
          }}>
            {products
              .filter(p => p.name.toLowerCase().includes(ingredientSearch.trim().toLowerCase()))
              .map(product => (
              <label key={product.id} style={{ 
                display: 'block', 
                marginBottom: '8px',
                cursor: 'pointer'
              }}>
                <input
                  type="checkbox"
                  checked={selectedIngredients.includes(product.id)}
                  onChange={() => toggleIngredient(product.id)}
                  style={{ marginRight: '8px' }}
                />
                {product.name} ({product.unit})
              </label>
            ))}
          </div>

          {selectedIngredients.length > 0 && (
            <div style={{ marginTop: 12 }}>
              <div style={{ marginBottom: 8, fontWeight: 600 }}>Выбранные ингредиенты:</div>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
                {selectedIngredients.map((id) => {
                  const p = products.find(x => x.id === id)
                  return (
                    <div key={id} style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
                      <button
                        type="button"
                        className="btn-outline"
                        onClick={() => toggleIngredient(id)}
                        style={{ textAlign: 'left', flex: 1, display: 'flex', justifyContent: 'space-between', gap: 12 }}
                        title="Убрать ингредиент"
                      >
                        <span>{p?.name || 'Ингредиент'}</span>
                        <span style={{ color: 'var(--text-muted)' }}>×</span>
                      </button>
                      <input
                        type="text"
                        value={ingredientAmounts[id] || ''}
                        onChange={(e) => setIngredientAmounts(a => ({ ...a, [id]: e.target.value }))}
                        placeholder="Напр. 200 г"
                        style={{
                          width: 160,
                          padding: '10px 12px',
                          borderRadius: 'var(--radius)',
                          border: '2px solid var(--border)'
                        }}
                      />
                    </div>
                  )
                })}
              </div>
            </div>
          )}

          {proposedIngredients.length > 0 && (
            <div style={{ marginTop: 16 }}>
              <div style={{ marginBottom: 8, fontWeight: 600 }}>Предложенные ингредиенты:</div>
              <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
                {proposedIngredients.map((p) => (
                  <div key={p.id} style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
                    <button
                      type="button"
                      className="btn-outline"
                      onClick={() => removeProposedIngredient(p.id)}
                      style={{ textAlign: 'left', flex: 1, display: 'flex', justifyContent: 'space-between', gap: 12 }}
                      title="Убрать ингредиент"
                    >
                      <span>{p.name} ({p.unit})</span>
                      <span style={{ color: 'var(--text-muted)' }}>×</span>
                    </button>
                    <input
                      type="text"
                      value={p.amount}
                      onChange={(e) => updateProposedAmount(p.id, e.target.value)}
                      placeholder="Количество (г/мл/шт)"
                      style={{
                        width: 160,
                        padding: '10px 12px',
                        borderRadius: 'var(--radius)',
                        border: '2px solid var(--border)'
                      }}
                    />
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>

        {/* Тип описания */}
        <div style={{ marginBottom: '24px' }}>
          <label style={{ 
            display: 'block', 
            marginBottom: '8px',
            fontWeight: '600',
            color: 'var(--text)'
          }}>
            Способ описания приготовления:
          </label>
          <div style={{ display: 'flex', gap: '16px' }}>
            <button
              type="button"
              onClick={() => setDescriptionType('step')}
              className={descriptionType === 'step' ? 'btn-primary' : 'btn-outline'}
            >
              Описать пошагово
            </button>
            <button
              type="button"
              onClick={() => setDescriptionType('text')}
              className={descriptionType === 'text' ? 'btn-primary' : 'btn-outline'}
            >
              Описать текстом
            </button>
          </div>
        </div>

        {/* Описание приготовления */}
        {descriptionType === 'step' ? (
          <div style={{ marginBottom: '24px' }}>
            <label style={{ 
              display: 'block', 
              marginBottom: '8px',
              fontWeight: '600',
              color: 'var(--text)'
            }}>
              Пошаговое описание: *
            </label>
            {steps.map((step, index) => (
              <div key={step.id} style={{ marginBottom: '16px', padding: '16px', border: '1px solid var(--border)', borderRadius: 'var(--radius)' }}>
                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '8px' }}>
                  <span style={{ fontWeight: '600' }}>Шаг {index + 1}</span>
                  {steps.length > 1 && (
                    <button
                      type="button"
                      onClick={() => removeStep(step.id)}
                      style={{
                        background: 'white',
                        color: '#ff6b6b',
                        border: '2px solid #ff6b6b',
                        padding: '6px 12px',
                        borderRadius: '8px',
                        cursor: 'pointer',
                        fontSize: '14px',
                        fontWeight: '500',
                        transition: 'all 0.2s ease'
                      }}
                      onMouseEnter={(e) => {
                        e.currentTarget.style.background = '#fff5f5'
                      }}
                      onMouseLeave={(e) => {
                        e.currentTarget.style.background = 'white'
                      }}
                    >
                      Удалить шаг
                    </button>
                  )}
                </div>
                <textarea
                  value={step.description}
                  onChange={e => updateStep(step.id, e.target.value)}
                  onInput={(e) => autoGrow(e.currentTarget)}
                  style={{
                    width: '100%',
                    padding: '8px',
                    borderRadius: 'var(--radius)',
                    border: '1px solid var(--border)',
                    minHeight: '60px',
                    resize: 'none'
                  }}
                  placeholder={`Описание шага ${index + 1}`}
                  required
                />

                <div style={{ marginTop: 10 }}>
                  {stepImagePreviews[step.id] && (
                    <div style={{ marginBottom: 8 }}>
                      <img
                        src={stepImagePreviews[step.id]}
                        alt="preview"
                        style={{ width: '100%', maxHeight: 220, objectFit: 'cover', borderRadius: 12, border: '1px solid var(--border)' }}
                      />
                    </div>
                  )}

                  <label style={{ display: 'inline-flex', alignItems: 'center', gap: 10 }}>
                    <input
                      type="file"
                      accept=".jpg,.jpeg,.png,.webp,.heic,.heif,image/jpeg,image/png,image/webp,image/heic,image/heif"
                      onChange={(e) => {
                        const f = e.target.files?.[0] || null
                        if (!f) {
                          setStepImage(step.id, null)
                          return
                        }
                        const err = validateImageFile(f)
                        if (err) {
                          alert(err)
                          e.currentTarget.value = ''
                          return
                        }
                        setStepImage(step.id, f)
                        e.currentTarget.value = ''
                      }}
                      style={{ display: 'none' }}
                    />
                    <span className="btn-outline" style={{ cursor: 'pointer' }}>Загрузить фото шага</span>
                    {stepImagePreviews[step.id] && (
                      <button
                        type="button"
                        className="btn-outline"
                        onClick={() => setStepImage(step.id, null)}
                      >
                        Убрать фото
                      </button>
                    )}
                  </label>
                </div>
              </div>
            ))}
            <button
              type="button"
              onClick={addStep}
              className="btn-outline"
              style={{ width: '100%' }}
            >
              + Добавить шаг
            </button>
          </div>
        ) : (
          <div style={{ marginBottom: '24px' }}>
            <label style={{ 
              display: 'block', 
              marginBottom: '8px',
              fontWeight: '600',
              color: 'var(--text)'
            }}>
              Текстовое описание: *
            </label>
            <textarea
              value={textDescription}
              onChange={e => setTextDescription(e.target.value)}
              onInput={(e) => autoGrow(e.currentTarget)}
              style={{
                width: '100%',
                padding: '12px 16px',
                borderRadius: 'var(--radius)',
                border: '2px solid var(--border)',
                fontSize: '1rem',
                minHeight: '150px',
                resize: 'none',
                transition: 'border-color 0.3s ease'
              }}
              placeholder="Опишите процесс приготовления..."
              required
            />
          </div>
        )}

        {/* Кнопки */}
        <div style={{ display: 'flex', gap: '16px', justifyContent: 'center' }}>
          <button
            type="button"
            onClick={() => navigate('/')}
            className="btn-outline"
            style={{ padding: '12px 24px' }}
          >
            Отмена
          </button>
          <button
            type="submit"
            className="btn-primary"
            style={{ padding: '12px 24px' }}
            disabled={loading}
          >
            {loading ? 'Отправка...' : 'Отправить на модерацию'}
          </button>
        </div>
      </form>
    </div>
  )
}
