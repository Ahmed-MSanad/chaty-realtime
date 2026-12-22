import { Component, inject } from '@angular/core';
import { ChatService } from '../../../../services/chat.service';
import { TitleCasePipe } from '@angular/common';
import { AuthService } from '../../../../services/auth.service';
import { MatIconModule } from '@angular/material/icon';

@Component({
  imports: [TitleCasePipe, MatIconModule],
  selector: 'app-chat-right-sidebar',
  styles: ``,
  templateUrl: './chat-right-sidebar.component.html',
})
export class ChatRightSidebarComponent {
  _chatService = inject(ChatService);
  _authService = inject(AuthService);
}
