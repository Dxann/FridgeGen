import { RecipeCard3D } from './RecipeCard3D'

type Recipe = {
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

export function RecipeGrid({ recipes, loading, hasMore, onLoadMore, cardHeight = 500 }: { recipes: Recipe[]; loading: boolean; hasMore: boolean; onLoadMore?: () => void; cardHeight?: number }) {
  return (
    <div style={{ paddingBottom: '32px' }}>
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: 24 }}>
        {recipes.map(r => <RecipeCard3D key={r.id} recipe={r} height={cardHeight} />)}
      </div>
      {loading && <p style={{ textAlign: 'center', padding: 24, color: 'var(--text-muted)' }}>Загрузка...</p>}
      {hasMore && !loading && onLoadMore && <div style={{ textAlign: 'center', padding: 24 }}><button className="btn-outline" onClick={onLoadMore}>Загрузить ещё</button></div>}
    </div>
  )
}
