import React, { createContext, useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';

type AuthContextType = {
    token: string | null;
    setToken: (t: string | null) => void;
    logout: () => void;
};

export const AuthContext = createContext<AuthContextType>({
    token: null, setToken: () => { }, logout: () => { }
});

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
    const [token, setTokenState] = useState<string | null>(null);
    const navigate = useNavigate();

    useEffect(() => {
        const t = localStorage.getItem('token');
        if (t) setTokenState(t);
    }, []);

    const setToken = (t: string | null) => {
        if (t) localStorage.setItem('token', t);
        else localStorage.removeItem('token');
        setTokenState(t);
    };

    const logout = () => {
        setToken(null);
        navigate('/login');
    };

    return <AuthContext.Provider value={{ token, setToken, logout }}>{children}</AuthContext.Provider>;
};
