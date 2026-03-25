export interface IRegisterRequest {
    email?: string;
    phoneNumber?: string;
    password: string;
    confirmPassword: string;
}

export interface IRegisterResponse {
    userId: string;
}