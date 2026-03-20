import { useParams } from 'react-router-dom'
import { useState, useEffect, useCallback } from 'react'
import { apiGet, apiPost } from '../api/client'
import { RecipeGrid } from '../components/RecipeGrid'
import { useAuth } from '../hooks/useAuth'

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

type Profile = {
  id: string
  userName: string
  displayName?: string
  avatarUrl?: string
  bio?: string
  followersCount: number
  followingCount: number
  isSubscribedByCurrentUser: boolean
  publishedRecipes: RecipeCard[]
}

type FollowUser = {
  id: string
  userName: string
  displayName?: string | null
  avatarUrl?: string | null
  isSubscribedByCurrentUser: boolean
}

export function ProfilePage() {
  const { userName } = useParams<{ userName: string }>()
  const { token, userId } = useAuth()
  const [profile, setProfile] = useState<Profile | null>(null)
  const [tab, setTab] = useState<'published' | 'my'>('published')
  const [myRecipes, setMyRecipes] = useState<RecipeCard[]>([])
  const [subscribed, setSubscribed] = useState(false)
  const [followersCount, setFollowersCount] = useState(0)
  const [followingCount, setFollowingCount] = useState(0)

  const [followModalOpen, setFollowModalOpen] = useState(false)
  const [followModalType, setFollowModalType] = useState<'followers' | 'following'>('followers')
  const [followSearch, setFollowSearch] = useState('')
  const [followUsers, setFollowUsers] = useState<FollowUser[]>([])
  const [followLoading, setFollowLoading] = useState(false)

  useEffect(() => {
    if (!userName) return
    apiGet<Profile>('/profiles/' + encodeURIComponent(userName)).then(p => {
      setProfile(p)
      setSubscribed(p.isSubscribedByCurrentUser)
      setFollowersCount(p.followersCount)
      setFollowingCount(p.followingCount)
    }).catch(() => setProfile(null))
  }, [userName]) // Add userName back to dependencies

  const openFollowModal = async (type: 'followers' | 'following') => {
    if (!profile) return
    setFollowModalType(type)
    setFollowModalOpen(true)
    setFollowSearch('')
    setFollowLoading(true)
    try {
      const res = await apiGet<{ users: FollowUser[] }>(`/profiles/${encodeURIComponent(profile.userName)}/${type}`)
      setFollowUsers(Array.isArray(res.users) ? res.users : [])
    } catch {
      setFollowUsers([])
    } finally {
      setFollowLoading(false)
    }
  }

  const toggleSubscribeInModal = async (u: FollowUser) => {
    if (!token || !profile) return
    if (u.id === userId) return

    try {
      await fetch(`/api/profiles/subscribe`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          Authorization: 'Bearer ' + token
        },
        body: JSON.stringify({ followingId: u.id })
      })

      setFollowUsers(prev => prev.map(x => (x.id === u.id ? { ...x, isSubscribedByCurrentUser: !x.isSubscribedByCurrentUser } : x)))

      const becameSubscribed = !u.isSubscribedByCurrentUser
      const isMyProfile = profile.id === userId
      if (isMyProfile && followModalType === 'following') {
        setFollowingCount(c => c + (becameSubscribed ? 1 : -1))
      }
    } catch {
    }
  }

  useEffect(() => {
    if (tab === 'my' && token && userId) {
      apiGet<RecipeCard[]>('/profiles/me/recipes').then(setMyRecipes).catch(() => setMyRecipes([]))
    }
  }, [tab, token, userId])

  useEffect(() => {
    const handler = (e: Event) => {
      const ce = e as CustomEvent<{ id: string }>
      if (!ce.detail?.id) return
      setMyRecipes(prev => (Array.isArray(prev) ? prev.filter((r: any) => r?.id !== ce.detail.id) : prev))
    }
    window.addEventListener('recipe:deleted', handler)
    return () => window.removeEventListener('recipe:deleted', handler)
  }, [])

  const subscribe = () => {
    if (!profile || !token) return
    fetch(`/api/profiles/subscribe`, {
      method: 'POST',
      headers: { 
        'Content-Type': 'application/json',
        Authorization: 'Bearer ' + token 
      },
      body: JSON.stringify({ followingId: profile.id })
    }).then(() => {
      setSubscribed(s => !s)
      setFollowersCount(c => c + (subscribed ? -1 : 1))
    }).catch(() => {})
  }

  if (!profile) return <div style={{ padding: 48, textAlign: 'center' }}>Загрузка...</div>

  const recipes = tab === 'published' ? profile.publishedRecipes : myRecipes

  return (
    <div style={{ maxWidth: 960, margin: '0 auto', padding: 24 }}>
      <div style={{ display: 'flex', alignItems: 'flex-start', gap: 24, marginBottom: 24 }}>
        {profile.avatarUrl && <img src={profile.avatarUrl} alt="" style={{ width: 80, height: 80, borderRadius: '50%', objectFit: 'cover' }} />}
        <div>
          <p style={{ color: 'var(--text-muted)', margin: '0 0 4px 0' }}>@{profile.userName}</p>
          <h1 style={{ fontSize: '1.1em', margin: '0 0 0px 0', fontWeight: 800, color: 'black' }}>
            {profile.displayName || profile.userName}
          </h1>
          {profile.bio && <p style={{ marginTop: 8 }}>{profile.bio}</p>}
          <p style={{ marginTop: 3 }}>
            <span
              style={{ cursor: 'pointer', userSelect: 'none' }}
              onClick={() => openFollowModal('followers')}
              title="Показать подписчиков"
            >
              Подписчиков: {followersCount}
            </span>
            {' · '}
            <span
              style={{ cursor: 'pointer', userSelect: 'none' }}
              onClick={() => openFollowModal('following')}
              title="Показать подписки"
            >
              Подписок: {followingCount}
            </span>
          </p>
          {token && profile.id !== userId && (
            subscribed ? (
              <button className="btn-outline" style={{ marginTop: 12 }} onClick={subscribe}>
                Вы подписаны
              </button>
            ) : (
              <span
                onClick={subscribe}
                style={{ marginTop: 12, display: 'inline-block', color: 'var(--gradient-start)', fontWeight: 700, cursor: 'pointer', userSelect: 'none' }}
              >
                Подписаться
              </span>
            )
          )}
        </div>
      </div>
      <div style={{ display: 'flex', gap: 16, marginBottom: 24 }}>
        <button className={tab === 'published' ? 'btn-primary' : 'btn-outline'} onClick={() => setTab('published')}>Опубликованные</button>
        {token && profile.id === userId && <button className={tab === 'my' ? 'btn-primary' : 'btn-outline'} onClick={() => setTab('my')}>Мои рецепты</button>}
      </div>
      <RecipeGrid recipes={recipes} loading={false} hasMore={false} />

      {followModalOpen && (
        <div
          style={{
            position: 'fixed',
            inset: 0,
            background: 'rgba(0,0,0,0.35)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            padding: 16,
            zIndex: 1000
          }}
          onClick={() => setFollowModalOpen(false)}
        >
          <div
            style={{
              width: 'min(560px, 100%)',
              background: 'white',
              borderRadius: 12,
              border: '1px solid var(--border)',
              boxShadow: '0 12px 30px rgba(0,0,0,0.15)',
              padding: 16
            }}
            onClick={(e) => e.stopPropagation()}
          >
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: 12, marginBottom: 12 }}>
              <div style={{ fontWeight: 800 }}>
                {followModalType === 'followers' ? 'Подписчики' : 'Подписки'}
              </div>
              <button className="btn-outline" type="button" onClick={() => setFollowModalOpen(false)}>
                Закрыть
              </button>
            </div>

            <input
              type="text"
              value={followSearch}
              onChange={(e) => setFollowSearch(e.target.value)}
              placeholder="Поиск по имени или логину"
              style={{ width: '100%', padding: 10, borderRadius: 10, border: '1px solid var(--border)', marginBottom: 12 }}
            />

            <div style={{ maxHeight: 420, overflowY: 'auto', display: 'flex', flexDirection: 'column', gap: 8 }}>
              {followLoading ? (
                <div style={{ padding: 12, color: 'var(--text-muted)' }}>Загрузка...</div>
              ) : (
                followUsers
                  .filter(u => {
                    const q = followSearch.trim().toLowerCase()
                    if (!q) return true
                    const dn = (u.displayName || '').toLowerCase()
                    const un = (u.userName || '').toLowerCase()
                    return dn.includes(q) || un.includes(q)
                  })
                  .map(u => (
                    <div
                      key={u.id}
                      style={{ display: 'flex', alignItems: 'center', gap: 12, border: '1px solid var(--border)', borderRadius: 12, padding: 10 }}
                    >
                      <img
                        src={u.avatarUrl || '/icons/default-avatar.svg'}
                        alt=""
                        style={{ width: 40, height: 40, borderRadius: '50%', objectFit: 'cover' }}
                      />
                      <div style={{ flex: 1, minWidth: 0 }}>
                        <div style={{ fontWeight: 700, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
                          {u.displayName || u.userName}
                        </div>
                        <div style={{ color: 'var(--text-muted)', fontSize: 13 }}>@{u.userName}</div>
                      </div>
                      <div style={{ display: 'flex', gap: 8 }}>
                        <button
                          type="button"
                          className="btn-outline"
                          onClick={() => window.location.href = `/profile/${u.userName}`}
                        >
                          Профиль
                        </button>
                        {token && u.id !== userId && (
                          <button
                            type="button"
                            className={u.isSubscribedByCurrentUser ? 'btn-outline' : 'btn-primary'}
                            onClick={() => toggleSubscribeInModal(u)}
                          >
                            {u.isSubscribedByCurrentUser ? 'Вы подписаны' : 'Подписаться'}
                          </button>
                        )}
                      </div>
                    </div>
                  ))
              )}
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
