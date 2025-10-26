import React, { useState, useContext } from 'react';
import API from '../api/api';
import { AuthContext } from '../context/AuthContext';

const Login: React.FC = () => {
    const [u, setU] = useState(''); const [p, setP] = useState(''); const [err, setErr] = useState('');
    const { setToken } = useContext(AuthContext);

    const submit = async (e: React.FormEvent) => {
        e.preventDefault();
        setErr('');
        try {
            const res = await API.post('/auth/login', { username: u, password: p });
            setToken(res.data.token);
        } catch (e: any) {
            setErr(e.response?.data || 'Login failed');
        }
    };

    return (
        <div style={{ maxWidth: 480 }}>
            <h3>Login</h3>
            {err && <div className="alert alert-danger">{err}</div>}
            <form onSubmit={submit}>
                <input className="form-control mb-2" value={u} onChange={e => setU(e.target.value)} placeholder="username" required />
                <input className="form-control mb-2" value={p} onChange={e => setP(e.target.value)} placeholder="password" type="password" required />
                <button className="btn btn-primary">Login</button>
            </form>
        </div>
    );
};
export default Login;
