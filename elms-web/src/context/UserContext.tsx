import React, { createContext, useContext, useState, useEffect } from 'react';
import type { User } from '../types';

interface UserContextType {
  currentUser: User | null;
  setCurrentUser: (user: User) => void;
  isLoading: boolean;
}

const UserContext = createContext<UserContextType | undefined>(undefined);

export const UserProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [currentUser, setCurrentUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    // Load last used user from localStorage or use default
    const savedUser = localStorage.getItem('elms_user');
    if (savedUser) {
      setCurrentUser(JSON.parse(savedUser));
    } else {
      // Default initial user (matches seed data)
      const defaultUser: User = {
        id: 'a1b2c3d4-e5f6-4a7b-8c9d-e0f1a2b3c4d5',
        name: 'John Doe',
        role: 'manager',
        isManager: true,
      };
      setCurrentUser(defaultUser);
      localStorage.setItem('elms_user', JSON.stringify(defaultUser));
    }
    setIsLoading(false);
  }, []);

  const handleSetCurrentUser = (user: User) => {
    setCurrentUser(user);
    localStorage.setItem('elms_user', JSON.stringify(user));
  };

  return (
    <UserContext.Provider value={{ currentUser, setCurrentUser: handleSetCurrentUser, isLoading }}>
      {children}
    </UserContext.Provider>
  );
};

export const useUser = () => {
  const context = useContext(UserContext);
  if (context === undefined) {
    throw new Error('useUser must be used within a UserProvider');
  }
  return context;
};
