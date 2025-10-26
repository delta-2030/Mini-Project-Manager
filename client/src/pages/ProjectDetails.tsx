import React, { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom';
import API from '../api/api';

type Task = { id: number; title: string; description?: string; isCompleted: boolean; dueDate?: string; };

const ProjectDetails: React.FC = () => {
    const { id } = useParams<{ id: string }>();
    const [tasks, setTasks] = useState<Task[]>([]);
    const [title, setTitle] = useState(''); const [desc, setDesc] = useState('');

    const load = async () => {
        if (!id) return;
        const res = await API.get(`/projects/${id}/tasks`);
        setTasks(res.data);
    };

    useEffect(() => { load(); }, [id]);

    const create = async () => {
        if (!id || !title) return;
        await API.post(`/projects/${id}/tasks`, { title, description: desc });
        setTitle(''); setDesc('');
        load();
    };

    const toggle = async (task: Task) => {
        await API.patch(`/projects/${id}/tasks/${task.id}/toggle`, !task.isCompleted);
        load();
    };

    return (
        <div>
            <h3>Project {id} - Tasks</h3>
            <ul className="list-group mb-3">
                {tasks.map(t => (
                    <li key={t.id} className="list-group-item d-flex justify-content-between align-items-center">
                        <div>
                            <input className="form-check-input me-2" type="checkbox" checked={t.isCompleted} onChange={() => toggle(t)} />
                            {t.title}
                            <div className="small text-muted">{t.description}</div>
                        </div>
                        <div>
                            <button className="btn btn-sm btn-danger" onClick={async () => { await API.delete(`/projects/${id}/tasks/${t.id}`); load(); }}>Delete</button>
                        </div>
                    </li>
                ))}
            </ul>

            <div>
                <h5>Add Task</h5>
                <input className="form-control mb-2" placeholder="Title" value={title} onChange={e => setTitle(e.target.value)} />
                <input className="form-control mb-2" placeholder="Description" value={desc} onChange={e => setDesc(e.target.value)} />
                <button className="btn btn-success" onClick={create}>Add Task</button>
            </div>
        </div>
    );
};

export default ProjectDetails;
