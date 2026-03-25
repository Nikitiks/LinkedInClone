import axios from 'axios';
import type { IRegisterRequest, IRegisterResponse } from '../types/auth';

const api = axios.create({
    baseURL: 'http://localhost:5000/api', /// what's the port of bakend?
});

export const registerUser = async (data: IRegisterRequest): Promise<IRegisterResponse> => {
    const response = await api.post<IRegisterResponse>('/auth/register', data);
    return response.data;
};