import { useState, useEffect } from 'react'
import { apiGet } from '../api/client'
import { RecipeGrid } from '../components/RecipeGrid'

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
  ingredients?: { productId: string; productName: string; productIconUrl?: string; amount: string; productUnit: string }[]
  categoryName: string
}

export function FavoritesPage() {
  const [data, setData] = useState<{ recipes: RecipeCard[]; hasMore: boolean }>({ recipes: [], hasMore: false })
  useEffect(() => {
    apiGet<{ recipes: RecipeCard[]; hasMore: boolean }>('/profiles/me/favorites?page=1&pageSize=12').then(setData).catch(() => setData({ recipes: [], hasMore: false }))
  }, [])
  return <div style={{ maxWidth: 900, margin: '0 auto', padding: 24 }}><h1 className="gradient-text" style={{ marginBottom: 24 }}>Избранное</h1><RecipeGrid recipes={data.recipes} loading={false} hasMore={data.hasMore} cardHeight={525} onLoadMore={() => {}} /></div>
}
