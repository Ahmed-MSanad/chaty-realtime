export interface IApiError {
    statusCode: number;
    code: string;
    errorMessage: string;
    errors?: Record<string, string[]>;
}
