import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { computed, inject, Service, signal, WritableSignal } from '@angular/core';
import { environment } from '../../environments/environment';
import { IUser } from '../interfaces/iuser.interface';
import { AuthService } from './auth.service';
import { IMessage } from '../interfaces/imessage.interface';
import { MatSnackBar } from '@angular/material/snack-bar';
import { IMessagePage } from '../interfaces/imessage-page';
import { IApiResponse } from '../interfaces/iapi-response.interface';

@Service()
export class ChatService {
    private hubConnection?: HubConnection;
    private readonly hubUrl: string = `${environment.hubUrl}/hub/chat`;
    usersList: WritableSignal<IUser[]> = signal([]);
    currentOpenedChatUserId: WritableSignal<string> = signal("");
    currentOpenedChatMessages: WritableSignal<IMessage[]> = signal([]);
    isLoadingChatMessages : WritableSignal<boolean> = signal(true);
    isThereMoreMessages: WritableSignal<boolean> = signal(true);
    toggleSideBar: WritableSignal<boolean> = signal(true);
    isDayMode: WritableSignal<boolean> = signal(localStorage.getItem('isDayMode') !== 'false');
    cursorId: number | null = null;
    cursorCreatedAt: string | null = null;
    
    private readonly _authService = inject(AuthService);
    private readonly _snackBar = inject(MatSnackBar);

    currentOpenedChatUser = computed(() => {
        const userId = this.currentOpenedChatUserId();
        return this.usersList().find(user => user.id === userId) ?? null;
    });

    constructor() {
        document.documentElement.classList.toggle('dark', !this.isDayMode());
    }

    async startConnection(){
        if(this.hubConnection?.state == HubConnectionState.Connected) return;

        if (!this.hubConnection){
            this.hubConnection = new HubConnectionBuilder().withUrl(this.hubUrl, {
                accessTokenFactory: () => this._authService.getAccessToken ?? ""
            }).withAutomaticReconnect().build();

            this.registerHubHandlers();
        }

        if (this.hubConnection.state === HubConnectionState.Disconnected) {
            await this.hubConnection.start().then(() => console.log("Connection started.")).catch(() => console.log("Connection Failed."));
            console.log("SignalR connection started.");
        }
    }

    private registerHubHandlers(): void {
        if(!this.hubConnection) return

        this.hubConnection.on("UsersList", (users: IUser[]) => {
            this.usersList.set(users.filter(u => u.id !== this._authService.currentUserDetails?.id));
        });

        this.hubConnection.on("NotifyUserTyping", (userId: string) => {
            this.usersList.update(users => users.map(u => {
                if(u.id === userId){
                    u.isTyping = true;
                }
                return u;
            }));
            setTimeout(() => {
                this.usersList.update(users => users.map(u =>{
                    if(u.id == userId){
                        u.isTyping = false;
                    }
                    return u;
                }))
            }, 2000);
        });

        this.hubConnection.on("ReceiveNewMessage", (newMessage: IMessage) => {
            let audio = new Audio("notification.wav");
            audio.play();
            document.title = "(1) new message";
            if(newMessage.senderId == this.currentOpenedChatUserId()){
                this.currentOpenedChatMessages.update((messages) => [...messages, newMessage]);
            }
            else{
                this.usersList.update(users => users.map(u => {u.unreadCount += u.id == newMessage.senderId? 1 : 0; return u;}));
            }
        });

        this.hubConnection.on("ReceiveMessages", (newMessages: IMessagePage) => {
            this.isLoadingChatMessages.set(true);
            this.currentOpenedChatMessages.update((messages) => [...newMessages.messages, ...messages]);
            this.cursorId = newMessages.nextCursorId;
            this.cursorCreatedAt = newMessages.nextCursorCreatedAt;
            this.isLoadingChatMessages.set(false);
            this.usersList.update(users => users.map(u => {u.unreadCount = u.id == this.currentOpenedChatUserId()? 0 : u.unreadCount; return u;}));
            if(!newMessages.hasMore){
                this.isThereMoreMessages.set(false);
                if(this.currentOpenedChatMessages().length == 0){
                    this._snackBar.open("No messages found!😒. Let's start chatting😃", "close", {duration: 3000, panelClass: ['success-snackbar']})
                }
                else{
                    this._snackBar.open("Here's you last messages. No more!🫤", "close", {duration: 3000, panelClass: ['success-snackbar']})
                }
            }
        });
    }

    stopConnection(){
        if(this.hubConnection?.state == HubConnectionState.Connected){
            this.hubConnection.stop().catch((error) => console.log(error));
        }
    }

    status(){
        return this.currentOpenedChatUser()?.isTyping? "Typing..." : this.currentOpenedChatUser()?.isOnline ? "Online" : "Offline";
    }

    onUserType(){
        this.hubConnection?.invoke("OnUserType", this.currentOpenedChatUserId()).catch((error) => console.log(error))
        .then((response: IApiResponse<boolean>) => {
            if (!response._isSucceeded) {
                this._snackBar.open(response._message ?? "Request failed", "Close", { duration: 3000, panelClass: ['error-snackbar'] });
                return;
            }
        })
        .catch((error) =>{
            console.log(error);
            this._snackBar.open("Connection error. Please try again.", "close", { duration: 3000, panelClass: ['error-snackbar'] })
        });;
    }

    sendMessage(message: string){
        this.hubConnection?.invoke("SendMessage", {receiverId: this.currentOpenedChatUserId(), content: message})
        .then((response: IApiResponse<IMessage>) => {
            if (!response._isSucceeded) {
                this._snackBar.open(response._message ?? "Request failed", "Close", { duration: 3000, panelClass: ['error-snackbar'] });
                return;
            }
            this.currentOpenedChatMessages.update(messages => [...messages, response._data]);
        })
        .catch((error) =>{
            console.log(error);
            this._snackBar.open("Connection error. Please try again.", "close", { duration: 3000, panelClass: ['error-snackbar'] })
        });
    }

    loadCurrentOpenedChatMessages(){
        this.hubConnection?.invoke("LoadCurrentOpenedChatMessages", this.currentOpenedChatUserId(), this.cursorId, this.cursorCreatedAt)
        .then((response: IApiResponse<boolean>) => {
            if (!response._isSucceeded) {
                this._snackBar.open(response._message ?? "Request failed", "Close", { duration: 3000, panelClass: ['error-snackbar'] });
                return;
            }
        })
        .catch((error) =>{
            console.log(error);
            this._snackBar.open("Connection error. Please try again.", "close", { duration: 3000, panelClass: ['error-snackbar'] })
        });;
    }
}
