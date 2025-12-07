import api from "./api";

export const getToDo = async () => {
    return await api.get("");
};

export const getToDoId = async (id) => {
    return await api.get(`/${id}`);
}

export const createToDo =  async (data) => {
    return await api.post("",data);
}

export const DeleteToDo = async (id) => {
    return await api.delete(`/${id}`);
}

export const UpdateToDo = async (id, data) => {
    return await api.put(`/${id}`,data);
}



