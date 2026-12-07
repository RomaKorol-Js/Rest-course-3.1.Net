using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCardImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                CREATE TABLE IF NOT EXISTS card_images (
                    id uuid NOT NULL,
                    file_name varchar(255) NOT NULL,
                    main_id uuid NOT NULL,
                    CONSTRAINT pk_card_images PRIMARY KEY (id)
                );

                CREATE UNIQUE INDEX IF NOT EXISTS ix_card_images_main_id
                    ON card_images (main_id);

                DO $$
                BEGIN
                    IF NOT EXISTS (
                        SELECT 1
                        FROM pg_constraint
                        WHERE conrelid = 'card_images'::regclass
                          AND confrelid = 'cards'::regclass
                          AND contype = 'f'
                          AND conkey = ARRAY[(
                              SELECT attnum FROM pg_attribute
                              WHERE attrelid = 'card_images'::regclass AND attname = 'main_id'
                          )]::smallint[]
                          AND confkey = ARRAY[(
                              SELECT attnum FROM pg_attribute
                              WHERE attrelid = 'cards'::regclass AND attname = 'id'
                          )]::smallint[]
                    ) THEN
                        ALTER TABLE card_images
                            ADD CONSTRAINT fk_card_images_cards_main_id
                            FOREIGN KEY (main_id) REFERENCES cards (id) ON DELETE CASCADE;
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "card_images");
        }
    }
}
