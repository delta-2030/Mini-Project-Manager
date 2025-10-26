// client/src/api/api.ts
import axios from "axios";

const API = axios.create({
    baseURL: process.env.REACT_APP_API_URL || "http://localhost:5020/api" // <-- use http, not https
});

API.interceptors.request.use(config => {
    const token = localStorage.getItem("token");
    if (token && config.headers) config.headers.Authorization = `Bearer ${token}`;
    return config;
});

export default API;
