import React, { useState } from 'react'; import { registerUser } from '../api/auth'; import { IRegisterRequest } from '../types/auth'; const Register = () => {
    const [formData, setFormData] = useState<IRegisterRequest>({
        email: '',
        password: '',
        confirmPassword: '',
    });

    const handleSubmit = async (e: React.SyntheticEvent<HTMLFormElement>) => {
        e.preventDefault();
        try {
            const result = await registerUser(formData);
            alert(`Success! User created, ID: ${result.userId}`);
        } catch (err) {
            alert("Error! Check console, maybe backend is not running.");
            console.error(err);
        }
    };

    return (
        <div className="flex flex-col items-center justify-center min-h-screen bg-gray-50 p-4">
            <div className="w-full max-w-md bg-white p-8 rounded-lg shadow-lg">
                <h1 className="text-3xl font-bold text-blue-700 mb-6 text-center">LinkedIn</h1>
                <h2 className="text-xl font-semibold mb-4">Registration</h2>
                <form onSubmit={handleSubmit} className="space-y-4">
                    <input
                        type="email"
                        placeholder="Email"
                        className="w-full p-3 border rounded border-gray-300"
                        onChange={e => setFormData({ ...formData, email: e.target.value })}
                    />
                    <input
                        type="password"
                        placeholder="Password"
                        className="w-full p-3 border rounded border-gray-300"
                        onChange={e => setFormData({ ...formData, password: e.target.value })}
                    />
                    <input
                        type="password"
                        placeholder="Confirm password"
                        className="w-full p-3 border rounded border-gray-300"
                        onChange={e => setFormData({ ...formData, confirmPassword: e.target.value })}
                    />
                    <button type="submit" className="w-full bg-blue-600 text-white py-3 rounded-full hover:bg-blue-700 font-bold">
                        Agree & Join
                    </button>
                </form>
            </div>
        </div>
    );
}; export default Register;