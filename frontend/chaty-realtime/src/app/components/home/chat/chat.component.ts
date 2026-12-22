import { Component, inject, OnInit } from '@angular/core';
import { ChatService } from '../../../services/chat.service';
import { ChatLeftSidebarComponent } from './chat-left-sidebar/chat-left-sidebar.component';
import { ChatWindowComponent } from './chat-window/chat-window.component';
import { ChatRightSidebarComponent } from './chat-right-sidebar/chat-right-sidebar.component';
import { NgClass } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  imports: [ChatLeftSidebarComponent, ChatWindowComponent, ChatRightSidebarComponent, NgClass, MatIconModule],
  selector: 'app-chat',
  styles: ``,
  templateUrl: './chat.component.html',
})
export class ChatComponent implements OnInit{
  readonly _chatService = inject(ChatService);
  
  ngOnInit(): void {
    this._chatService.startConnection();
  }
}
