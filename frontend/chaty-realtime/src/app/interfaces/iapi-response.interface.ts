export interface IApiResponse<T> {
    _isSucceeded : boolean;
    _data : T;
    _error : string;
    _message : string;
}
