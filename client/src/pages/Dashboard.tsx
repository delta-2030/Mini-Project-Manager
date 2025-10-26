import React, { useEffect, useState } from 'react';
import API from '../api/api';
import { Link } from 'react-router-dom';

type Project = { id: number; title: string; description?: string; createdAt?: string; };

const Dashboard: React.FC = () => {
    const [projects, setProjects] = useState<Project[]>([]);
    const [title, setTitle] = useState(''); const [desc, setDesc] = useState('');
    const [loading, setLoading] = useState(true);

    const load = async () => {
        setLoading(true);
        try { const res = await API.get('/projects'); setProjects(res.data); }
        catch (err) { console.error(err); }
        setLoading(false);
    };

    useEffect(() => { load(); }, []);

    const create = async () => {
        if (!title) return;
        try {
            await API.post('/projects', { title, description: desc });
            setTitle(''); setDesc('');
            load();
        } catch (e) { console.error(e); }
    };

    const remove = async (id: number) => {
        if (!window.confirm('Delete project?')) return;
        try { await API.delete(`/projects/${id}`); load(); } catch (e) { console.error(e); }
    };

    if (loading) return <div>Loading...</div>;
    return (
        <div>
            <h3>Projects</h3>
            <ul className="list-group mb-3">
                {projects.map(p => (
                    <li key={p.id} className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <Link to={`/projects/${p.id}`}>{p.title}</Link>
                            <div className="text-muted small">{p.description}</div>
                        </div>
                        <div>
                            <button className="btn btn-sm btn-danger" onClick={() => remove(p.id)}>Delete</button>
                        </div>
                    </li>
                ))}
            </ul>

            <div>
                <h5>Create Project</h5>
                <input className="form-control mb-2" placeholder="Title" value={title} onChange={e => setTitle(e.target.value)} />
                <input className="form-control mb-2" placeholder="Description" value={desc} onChange={e => setDesc(e.target.value)} />
                <button className="btn btn-success" onClick={create}>Create</button>
            </div>
        </div>
    );
};

export default Dashboard;
