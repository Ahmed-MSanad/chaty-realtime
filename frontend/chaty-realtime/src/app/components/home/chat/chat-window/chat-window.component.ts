import { Component, inject } from '@angular/core';
import { ChatService } from '../../../../services/chat.service';
import { NgClass, TitleCasePipe } from '@angular/common';
import { ChatBoxComponent } from '../chat-box/chat-box.component';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { AuthService } from '../../../../services/auth.service';

@Component({
  imports: [TitleCasePipe, ChatBoxComponent, FormsModule, MatIconModule, NgClass],
  selector: 'app-chat-window',
  styles: ``,
  templateUrl: './chat-window.component.html',
})
export class ChatWindowComponent {
  messageContent: string = "";

  _chatService = inject(ChatService);
  _authService = inject(AuthService);
  

  sendMessage(){
    if(!this.messageContent) return;
    this._chatService.sendMessage(this.messageContent);
    this.messageContent = "";
  }

  returnBack(){
    this._chatService.currentOpenedChatUserId.set("");
  }
}
