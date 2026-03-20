import { createContext, useContext, useState, useCallback } from 'react'

type AuthContextType = {
  token: string | null
  userId: string | null
  userName: string | null
  login: (t: string, uid: string, uname: string) => void
  logout: () => void
}

const AuthContext = createContext<AuthContextType | null>(null)

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [token, setToken] = useState<string | null>(() => localStorage.getItem('token'))
  const [userId, setUserId] = useState<string | null>(() => localStorage.getItem('userId'))
  const [userName, setUserName] = useState<string | null>(() => localStorage.getItem('userName'))
  const login = useCallback((t: string, uid: string, uname: string) => {
    localStorage.setItem('token', t); localStorage.setItem('userId', uid); localStorage.setItem('userName', uname)
    setToken(t); setUserId(uid); setUserName(uname)
  }, [])
  const logout = useCallback(() => {
    localStorage.removeItem('token'); localStorage.removeItem('userId'); localStorage.removeItem('userName'); localStorage.removeItem('avatarUrl')
    setToken(null); setUserId(null); setUserName(null)
  }, [])
  return <AuthContext.Provider value={{ token, userId, userName, login, logout }}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth in AuthProvider')
  return ctx
}
