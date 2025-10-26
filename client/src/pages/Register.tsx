import React, { useState } from "react";
import API from "../api/api";
import { useNavigate } from "react-router-dom";

/**
 * Convert various server error shapes into a single user-facing string.
 */
function formatServerError(err: any): string {
    const resp = err?.response;
    const data = resp?.data ?? err?.message ?? err;

    if (!resp) {
        // network or axios-level error
        return typeof data === "string" ? data : String(data);
    }

    // If server returned a plain string message
    if (typeof data === "string") return data;

    // ProblemDetails style from ASP.NET Core
    if (data?.title && data?.status) {
        // model validation details inside errors
        if (data.errors && typeof data.errors === "object") {
            const parts: string[] = [];
            for (const key of Object.keys(data.errors)) {
                const val = data.errors[key];
                if (Array.isArray(val)) parts.push(`${key}: ${val.join(", ")}`);
                else parts.push(`${key}: ${String(val)}`);
            }
            if (parts.length) return `${data.title}: ${parts.join(" • ")}`;
        }
        // fallback to title
        return data.title;
    }

    // If server returns { errors: { field: ["err"] } } without title
    if (data?.errors && typeof data.errors === "object") {
        const parts: string[] = [];
        for (const key of Object.keys(data.errors)) {
            const val = data.errors[key];
            if (Array.isArray(val)) parts.push(`${key}: ${val.join(", ")}`);
            else parts.push(`${key}: ${String(val)}`);
        }
        if (parts.length) return parts.join(" • ");
    }

    // fallback: try JSON-stringify
    try {
        return JSON.stringify(data);
    } catch {
        return String(data);
    }
}

const Register: React.FC = () => {
    const [username, setUsername] = useState("");
    const [password, setPassword] = useState("");
    const [msg, setMsg] = useState<string | null>(null);
    const [isError, setIsError] = useState(false);
    const navigate = useNavigate();

    const submit = async (e: React.FormEvent) => {
        e.preventDefault();
        setMsg(null);
        setIsError(false);

        // quick client-side checks to reduce roundtrips
        if (username.trim().length < 3) {
            setIsError(true);
            setMsg("Username must be at least 3 characters.");
            return;
        }
        if (password.length < 6) {
            setIsError(true);
            setMsg("Password must be at least 6 characters.");
            return;
        }

        try {
            const res = await API.post("/auth/register", { username: username.trim(), password });
            // you can inspect res.data if needed
            setIsError(false);
            setMsg("Registered successfully — redirecting to login...");
            setTimeout(() => navigate("/login"), 900);
        } catch (err: any) {
            console.error("Register error raw:", err);
            const userFacing = formatServerError(err);
            setIsError(true);
            setMsg(userFacing || "Registration failed");
            console.error("Register error processed:", { message: userFacing, status: err?.response?.status, data: err?.response?.data });
        }
    };

    return (
        <div style={{ maxWidth: 480 }}>
            <h3>Register</h3>

            {msg && (
                <div className={isError ? "alert alert-danger" : "alert alert-info"} role="alert">
                    {msg}
                </div>
            )}

            <form onSubmit={submit}>
                <input
                    className="form-control mb-2"
                    placeholder="username"
                    value={username}
                    onChange={(e) => setUsername(e.target.value)}
                    required
                    minLength={3}
                />

                <input
                    className="form-control mb-2"
                    placeholder="password"
                    type="password"
                    value={password}
                    onChange={(e) => setPassword(e.target.value)}
                    required
                    minLength={6}
                />

                <button className="btn btn-primary" type="submit">
                    Register
                </button>
            </form>
        </div>
    );
};

export default Register;
