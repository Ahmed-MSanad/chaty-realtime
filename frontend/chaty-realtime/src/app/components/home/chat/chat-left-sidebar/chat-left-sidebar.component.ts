import { Component, effect, inject, OnInit, signal, WritableSignal } from '@angular/core';
import { IUser } from '../../../../interfaces/iuser.interface';
import { AuthService } from '../../../../services/auth.service';
import { NgClass, TitleCasePipe } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { ChatService } from '../../../../services/chat.service';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [TitleCasePipe, MatIconModule, MatMenuModule, FormsModule, NgClass],
  selector: 'app-chat-left-sidebar',
  styles: ``,
  templateUrl: './chat-left-sidebar.component.html',
})
export class ChatLeftSidebarComponent implements OnInit{
  currentUser: IUser | null = null;
  searchedUsersList: WritableSignal<IUser[]> = signal([]);
  searchUserName: WritableSignal<string> = signal("");
  
  readonly _authService = inject(AuthService);
  readonly _chatService = inject(ChatService);

  ngOnInit(): void {
    this.currentUser = this._authService.currentUserDetails;
  }
  
  constructor() {
    effect(() => {
      this.searchUsers(this._chatService.usersList());
    });
  }

  logout(){
    this._chatService.currentOpenedChatUserId.set("");
    this._authService.logout();
    this._chatService.stopConnection();
  }

  openChatWindow(userId : string){
    this._chatService.currentOpenedChatUserId.set(userId);
    this._chatService.cursorId = null;
    this._chatService.cursorCreatedAt = null;
    this._chatService.currentOpenedChatMessages.set([]);
    this._chatService.isThereMoreMessages.set(true);
    this._chatService.toggleSideBar.set(false);
    this._chatService.loadCurrentOpenedChatMessages();
  }

  searchUsers(userList: IUser[] = this._chatService.usersList()){
    if(!this.searchUserName()){
      this.searchedUsersList.set(this._chatService.usersList());
      return;
    }
    this.searchedUsersList.set(userList.filter(u => u.fullName.toLocaleLowerCase().indexOf(this.searchUserName().toLocaleLowerCase()) !== -1));
  }

  toggleMode(){
    this._chatService.isDayMode.update((old) => !old);
    localStorage.setItem("isDayMode", `${this._chatService.isDayMode()}`);
    window.document.documentElement.classList.toggle("dark", !this._chatService.isDayMode());
  }
}
