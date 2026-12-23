import { HubConnection, HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr';
import { inject, Service, signal, WritableSignal } from '@angular/core';
import { environment } from '../../environments/environment';
import { IUser } from '../interfaces/iuser.interface';
import { AuthService } from './auth.service';
import { IMessage } from '../interfaces/imessage.interface';
import { MatSnackBar } from '@angular/material/snack-bar';
import { IMessagePage } from '../interfaces/imessage-page';

@Service()
export class ChatService {
    private hubConnection?: HubConnection;
    private readonly hubUrl: string = `${environment.hubUrl}/hub/chat`;
    usersList: WritableSignal<IUser[]> = signal([]);
    currentOpenedChatUser: WritableSignal<IUser> = signal({} as IUser);
    currentOpenedChatMessages: WritableSignal<IMessage[]> = signal([]);
    isLoadingChatMessages : WritableSignal<boolean> = signal(true);
    isThereMoreMessages: WritableSignal<boolean> = signal(true);
    toggleSideBar: WritableSignal<boolean> = signal(true);
    isDayMode: WritableSignal<boolean> = signal(localStorage.getItem('isDayMode') !== 'false');
    cursorId: number | null = null;
    cursorCreatedAt: string | null = null;
    
    private readonly _authService = inject(AuthService);
    private readonly _snackBar = inject(MatSnackBar);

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
            if(newMessage.senderId == this.currentOpenedChatUser().id){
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
            this.usersList.update(users => users.map(u => {u.unreadCount = u.id == this.currentOpenedChatUser().id? 0 : u.unreadCount; return u;}));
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
        this.hubConnection?.invoke("OnUserType", this.currentOpenedChatUser().id).catch((error) => console.log(error));
    }

    sendMessage(message: string){
        this.hubConnection?.invoke("SendMessage", {receiverId: this.currentOpenedChatUser()?.id!, content: message})
        .then(() => {
            this.currentOpenedChatMessages.update(messages => [
                ...messages,
                {
                    id: 0,
                    content: message,
                    createdAt: new Date().toString(),
                    isRead: false,
                    senderId: this._authService.currentUserDetails?.id!,
                    receiverId: this.currentOpenedChatUser()?.id!
                }
            ]);
        })
        .catch((error: Error) =>{
            this._snackBar.open(error.message, "close", { duration: 3000, panelClass: ['error-snackbar'] })
        });
    }

    loadCurrentOpenedChatMessages(){
        this.hubConnection?.invoke("LoadCurrentOpenedChatMessages", this.currentOpenedChatUser().id, this.cursorId, this.cursorCreatedAt);
    }
}
