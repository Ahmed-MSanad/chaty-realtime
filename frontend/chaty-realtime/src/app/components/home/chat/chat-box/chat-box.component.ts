import { Component, effect, ElementRef, inject, viewChild } from '@angular/core';
import { ChatService } from '../../../../services/chat.service';
import { AuthService } from '../../../../services/auth.service';
import { DatePipe } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinner } from '@angular/material/progress-spinner';

@Component({
  imports: [DatePipe, MatIconModule, MatProgressSpinner],
  selector: 'app-chat-box',
  styles: `
    .chat-box{
      height: 70vh;
      overflow: hidden;
      overflow-y: scroll;
      scroll-behavior: smooth;
      padding: 10px;
      background-color: #f5f5f5;
      border-radius: 5px;
      box-shadow: 0 0 10px rgba(0,0,0,0.1);
      flex-direction: column;
    }
    .chat-box::-webkit-scrollbar-track{
      background-color: transparent;
      border-radius: 10px;
    }
    .chat-box::-webkit-scrollbar{
      width: 5px;
      transition: 0.3s;
    }
    .chat-box:hover::-webkit-scrollbar{
      width: 5px;
    }
    .chat-box:hover::-webkit-scrollbar-thumb{
      background: gray;
      border-radius: 10px;
    }
    .chat-box::-webkit-scrollbar-thumb:hover{
      background: #555;
    }
    .chat-icon{
      width: 40px;
      height: 40px;
      font-size: 48px;
    }
  `,
  templateUrl: './chat-box.component.html',
})
export class ChatBoxComponent{
  chatBox = viewChild<ElementRef<HTMLElement>>('chatBox');

  _chatService = inject(ChatService);
  _authService = inject(AuthService);

  loadMoreMessages(){    
    this._chatService.loadCurrentOpenedChatMessages();
  }

  private lastId?: number | string;

  constructor() {
    effect(() => {
      const lastMsgId = this._chatService.currentOpenedChatMessages().at(-1)?.id;
      if (lastMsgId === this.lastId) return;
      this.lastId = lastMsgId;
      const el = this.chatBox()?.nativeElement;
      if (!el) return;
      queueMicrotask(() => requestAnimationFrame(() => {
        el.scrollTop = el.scrollHeight;
      }));
    });
  }
}
