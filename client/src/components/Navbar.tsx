import React, { useContext } from 'react';
import { Link } from 'react-router-dom';
import { AuthContext } from '../context/AuthContext';

const Navbar: React.FC = () => {
    const { token, logout } = useContext(AuthContext);
    return (
        <nav className="navbar navbar-expand-lg navbar-light bg-light mb-3">
            <div className="container">
                <Link className="navbar-brand" to="/">MiniPM</Link>
                <div>
                    {token ? <button className="btn btn-outline-secondary" onClick={logout}>Logout</button> :
                        <>
                            <Link className="btn btn-link" to="/login">Login</Link>
                            <Link className="btn btn-link" to="/register">Register</Link>
                        </>}
                </div>
            </div>
        </nav>
    );
};
export default Navbar;
