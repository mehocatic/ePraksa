using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ePraksa.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class init_clean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_user_ReceiverId",
                table: "ChatMessages");

            migrationBuilder.DropForeignKey(
                name: "FK_ChatMessages_user_SenderId",
                table: "ChatMessages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ChatMessages",
                table: "ChatMessages");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "user");

            migrationBuilder.RenameTable(
                name: "ChatMessages",
                newName: "chat_message");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "chat_message",
                newName: "content");

            migrationBuilder.RenameColumn(
                name: "SenderId",
                table: "chat_message",
                newName: "sender_id");

            migrationBuilder.RenameColumn(
                name: "ReceiverId",
                table: "chat_message",
                newName: "receiver_id");

            migrationBuilder.RenameColumn(
                name: "IsRead",
                table: "chat_message",
                newName: "is_read");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "chat_message",
                newName: "message_id");

            migrationBuilder.RenameColumn(
                name: "SentDate",
                table: "chat_message",
                newName: "sent_at");

            migrationBuilder.RenameIndex(
                name: "IX_ChatMessages_SenderId",
                table: "chat_message",
                newName: "IX_chat_message_sender_id");

            migrationBuilder.RenameIndex(
                name: "IX_ChatMessages_ReceiverId",
                table: "chat_message",
                newName: "IX_chat_message_receiver_id");

            migrationBuilder.AlterColumn<string>(
                name: "content",
                table: "chat_message",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);

            migrationBuilder.AlterColumn<bool>(
                name: "is_read",
                table: "chat_message",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddPrimaryKey(
                name: "PK_chat_message",
                table: "chat_message",
                column: "message_id");

            migrationBuilder.AddForeignKey(
                name: "FK_chat_message_user_receiver_id",
                table: "chat_message",
                column: "receiver_id",
                principalTable: "user",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_chat_message_user_sender_id",
                table: "chat_message",
                column: "sender_id",
                principalTable: "user",
                principalColumn: "user_id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_chat_message_user_receiver_id",
                table: "chat_message");

            migrationBuilder.DropForeignKey(
                name: "FK_chat_message_user_sender_id",
                table: "chat_message");

            migrationBuilder.DropPrimaryKey(
                name: "PK_chat_message",
                table: "chat_message");

            migrationBuilder.RenameTable(
                name: "chat_message",
                newName: "ChatMessages");

            migrationBuilder.RenameColumn(
                name: "content",
                table: "ChatMessages",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "sender_id",
                table: "ChatMessages",
                newName: "SenderId");

            migrationBuilder.RenameColumn(
                name: "receiver_id",
                table: "ChatMessages",
                newName: "ReceiverId");

            migrationBuilder.RenameColumn(
                name: "is_read",
                table: "ChatMessages",
                newName: "IsRead");

            migrationBuilder.RenameColumn(
                name: "message_id",
                table: "ChatMessages",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "sent_at",
                table: "ChatMessages",
                newName: "SentDate");

            migrationBuilder.RenameIndex(
                name: "IX_chat_message_sender_id",
                table: "ChatMessages",
                newName: "IX_ChatMessages_SenderId");

            migrationBuilder.RenameIndex(
                name: "IX_chat_message_receiver_id",
                table: "ChatMessages",
                newName: "IX_ChatMessages_ReceiverId");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "user",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "ChatMessages",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRead",
                table: "ChatMessages",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChatMessages",
                table: "ChatMessages",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_user_ReceiverId",
                table: "ChatMessages",
                column: "ReceiverId",
                principalTable: "user",
                principalColumn: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessages_user_SenderId",
                table: "ChatMessages",
                column: "SenderId",
                principalTable: "user",
                principalColumn: "user_id");
        }
    }
}
