import { useState, useEffect } from 'react'
import { useSearchParams } from 'react-router-dom'
import { apiGet } from '../api/client'
import { BannerSlider } from '../components/BannerSlider'
import { CategoryList } from '../components/CategoryList'
import { RecipeGrid } from '../components/RecipeGrid'
import { FilterPanel } from '../components/FilterPanel'

type RecipesResponse = { recipes: RecipeCard[]; totalCount: number; hasMore: boolean }
type RecipeCard = {
  id: string
  title: string
  description: string
  cookingTimeMinutes: number
  caloriesPerServing?: number
  servingsCount: number
  status: number
  likesCount: number
  commentsCount: number
  viewsCount: number
  isLikedByCurrentUser: boolean
  isInFavorites: boolean
  imageUrls: string[]
  author: { id: string; userName: string; displayName?: string | null; avatarUrl?: string }
  isSubscribedToAuthor: boolean
  ingredientsCount: number
  ingredients?: { productId: string; productName: string; productIconUrl?: string; amount: string }[]
  categoryId: string
  categoryName: string
}

export function HomePage() {
  const [searchParams] = useSearchParams()
  const search = searchParams.get('search') || ''
  const [recipes, setRecipes] = useState<RecipeCard[]>([])
  const [page, setPage] = useState(1)
  const [hasMore, setHasMore] = useState(true)
  const [loading, setLoading] = useState(true)
  const [filters, setFilters] = useState<Record<string, unknown>>({})

  useEffect(() => {
    setPage(1)
    setRecipes([])
    setHasMore(true)
  }, [search, filters])

  useEffect(() => {
    setLoading(true)
    const q = new URLSearchParams()
    q.set('page', String(page))
    q.set('pageSize', '6')
    if (search) q.set('search', search)
    if (filters.categoryId) q.set('categoryId', String(filters.categoryId))
    if (filters.sortBy) q.set('sortBy', String(filters.sortBy))
    if (filters.maxCalories) q.set('maxCalories', String(filters.maxCalories))
    if (filters.maxCookingTime) q.set('maxCookingTimeMinutes', String(filters.maxCookingTime))
    apiGet<RecipesResponse>('/recipes?' + q.toString())
      .then(r => {
        setRecipes(prev => (page === 1 ? r.recipes : [...prev, ...r.recipes]))
        setHasMore(r.hasMore)
      })
      .catch(() => setHasMore(false))
      .finally(() => setLoading(false))
  }, [page, search, filters])

  return (
    <div style={{ maxWidth: 1280, margin: '0 auto', padding: '24px 16px' }}>
      {/* Горизонтальный баннер - центрирован */}
      <div style={{ display: 'flex', justifyContent: 'center', marginBottom: '16px' }}>
        <div style={{ width: '100%', maxWidth: '1200px' }}>
          <BannerSlider />
        </div>
      </div>
      
      {/* Основной контент */}
      <div style={{ 
        display: 'flex', 
        justifyContent: 'center',
        alignItems: 'flex-start'
      }}>
        <div style={{ 
          flex: 1, 
          maxWidth: '900px',
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center'
        }}>
          {/* Категории - центрированы */}
          <div style={{ 
            width: '100%', 
            display: 'flex', 
            justifyContent: 'center',
            marginBottom: '0px'
          }}>
            <div style={{ width: '100%', maxWidth: '800px' }}>
              <CategoryList onSelect={id => setFilters(f => ({ ...f, categoryId: id || undefined }))} />
            </div>
          </div>
          
          {/* Фильтры - центрированы */}
          <div style={{ 
            width: '100%', 
            display: 'flex', 
            justifyContent: 'center',
            marginBottom: '0px'
          }}>
            <div style={{ width: '100%', maxWidth: '900px' }}>
              <FilterPanel filters={filters} onChange={setFilters} />
            </div>
          </div>
          
          {/* Рецепты - центрированы */}
          <div style={{ 
            width: '100%', 
            display: 'flex', 
            justifyContent: 'center'
          }}>
            <div style={{ width: '100%' }}>
              <RecipeGrid 
                recipes={recipes} 
                loading={loading} 
                hasMore={hasMore} 
                onLoadMore={() => setPage(p => p + 1)} 
              />
            </div>
          </div>
        </div>
      </div>
    </div>
  )
}
