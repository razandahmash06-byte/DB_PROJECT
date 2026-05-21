
CREATE TABLE Members (
    member_id INTEGER PRIMARY KEY,
    name VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    join_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Books (
    book_id INTEGER PRIMARY KEY,
    title VARCHAR(200) NOT NULL,
    author VARCHAR(100),
    description VARCHAR(500),
    suggested_by INTEGER,
    suggested_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (suggested_by) REFERENCES Members(member_id)
        ON DELETE SET NULL
);



CREATE TABLE Votes (
    vote_id INTEGER PRIMARY KEY,
    member_id INTEGER NOT NULL,
    book_id INTEGER NOT NULL,
    vote_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (member_id) REFERENCES Members(member_id)
        ON DELETE CASCADE,
    FOREIGN KEY (book_id) REFERENCES Books(book_id)
        ON DELETE CASCADE
);



CREATE TABLE Meetings (
    meeting_id INTEGER PRIMARY KEY,
    book_id INTEGER,
    meeting_date TIMESTAMP NOT NULL,
    location VARCHAR(200),
    FOREIGN KEY (book_id) REFERENCES Books(book_id)
        ON DELETE CASCADE
);


CREATE TABLE Comments (
    comment_id INTEGER PRIMARY KEY,
    member_id INTEGER,
    book_id INTEGER,
    comment_text VARCHAR(500) NOT NULL,
    comment_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (member_id) REFERENCES Members(member_id)
        ON DELETE CASCADE,
    FOREIGN KEY (book_id) REFERENCES Books(book_id)
        ON DELETE CASCADE
);





ALTER TABLE Members
ADD updated_at TIMESTAMP;


ALTER TABLE Meetings MODIFY (meeting_date DATE);