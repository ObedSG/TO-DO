import axios from "axios";
const api = axios.create({
    //importnado bas url de env
    // baseURL: import.meta.env.VITE_API_URL
  baseURL:'http://localhost:5071/api/todo'
});

export default api;

